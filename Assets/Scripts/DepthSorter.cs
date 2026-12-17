using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using FrostGame.Environment;

[RequireComponent(typeof(SpriteRenderer))]
public class DepthSorter : MonoBehaviour
{
    [Tooltip("Local Y of the line where things go behind this object.")]
    public float sortLineYOffset = 0f;

    [Tooltip("Layers of entities that should be sorted (set to Enemy and Player).")]
    public LayerMask enemyLayers;

    private SpriteRenderer _sr;
    private HidingSpot _spot;

    // Stores each renderer's unmodified base sortingOrder when first seen
    private readonly Dictionary<SpriteRenderer, int> _baseOrders = new Dictionary<SpriteRenderer, int>();
    private readonly Dictionary<GameObject, int> _baseGroupOrders = new Dictionary<GameObject, int>();

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _spot = GetComponent<HidingSpot>();
    }

    bool IsTarget(Collider2D c)
    {
        if (c.CompareTag("Player")) return true;
        return (enemyLayers.value & (1 << c.gameObject.layer)) != 0;
    }

    Transform EntityRoot(Collider2D c) =>
        c.attachedRigidbody ? c.attachedRigidbody.transform : c.transform;

    void OnTriggerStay2D(Collider2D other)
    {
        if (!IsTarget(other)) return;

        Transform root = EntityRoot(other);
        bool hiding = _spot != null && _spot.IsHiding(root);

        // When hiding, force behind grass; otherwise compare feet Y to sort line
        bool behindGrass;
        if (hiding)
        {
            behindGrass = true;
        }
        else
        {
            float line = transform.position.y + sortLineYOffset;
            float feetY = other.bounds.min.y;
            behindGrass = feetY > line;
        }

        // Single SortingGroup path
        var group = root.GetComponentInChildren<SortingGroup>();
        if (group != null)
        {
            if (!_baseGroupOrders.ContainsKey(group.gameObject))
                _baseGroupOrders[group.gameObject] = group.sortingOrder;

            int baseOrder = _baseGroupOrders[group.gameObject];
            group.sortingOrder = behindGrass ? _sr.sortingOrder - 1 : _sr.sortingOrder + 1;
            if (group.sortingOrder == baseOrder && !behindGrass)
                group.sortingOrder = _sr.sortingOrder + 1;
            return;
        }

        // Multi-SpriteRenderer path: preserve relative order between all parts
        var renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length == 0) return;

        int minBase = int.MaxValue;
        int maxBase = int.MinValue;

        foreach (var r in renderers)
        {
            if (r == null) continue;
            if (!_baseOrders.ContainsKey(r))
                _baseOrders[r] = r.sortingOrder;

            int b = _baseOrders[r];
            if (b < minBase) minBase = b;
            if (b > maxBase) maxBase = b;
        }

        if (minBase == int.MaxValue) return;

        // Shift all renderers by the same offset so head (10), torso (5), limbs keep relative order
        int shift = behindGrass
            ? (_sr.sortingOrder - 1) - maxBase
            : (_sr.sortingOrder + 1) - minBase;

        foreach (var r in renderers)
        {
            if (r == null) continue;
            r.sortingOrder = _baseOrders[r] + shift;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Transform root = EntityRoot(other);

        var group = root.GetComponentInChildren<SortingGroup>();
        if (group != null && _baseGroupOrders.TryGetValue(group.gameObject, out int origGroup))
        {
            group.sortingOrder = origGroup;
            _baseGroupOrders.Remove(group.gameObject);
            return;
        }

        var renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var r in renderers)
        {
            if (r == null) continue;
            if (_baseOrders.TryGetValue(r, out int origOrder))
            {
                r.sortingOrder = origOrder;
                _baseOrders.Remove(r);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 p = transform.position + Vector3.up * sortLineYOffset;
        Gizmos.DrawLine(p + Vector3.left * 3f, p + Vector3.right * 3f);
    }
}
