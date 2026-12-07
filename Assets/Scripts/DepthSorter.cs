using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using FrostGame.Environment;

[RequireComponent(typeof(SpriteRenderer))]
public class DepthSorter : MonoBehaviour
{
    [Tooltip("Local Y of the line where things go behind this object.")]
    public float sortLineYOffset = 0f;

    [Tooltip("Layers of enemies that should be sorted (set to Enemy).")]
    public LayerMask enemyLayers;

    private SpriteRenderer _sr;
    private HidingSpot _spot;
    private readonly Dictionary<GameObject, int> _original = new Dictionary<GameObject, int>();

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

    bool IsHidingHere(Collider2D c)
    {
        if (_spot == null || _spot.Occupant == null) return false;
        return c.transform.IsChildOf(_spot.Occupant) || _spot.Occupant.IsChildOf(c.transform);
    }

    GameObject Key(Collider2D c) =>
        c.attachedRigidbody ? c.attachedRigidbody.gameObject : c.gameObject;

    void OnTriggerStay2D(Collider2D other)
    {
        if (!IsTarget(other) || IsHidingHere(other)) return;

        var group = other.GetComponentInParent<SortingGroup>();
        var sr = group == null ? other.GetComponentInParent<SpriteRenderer>() : null;
        if (group == null && sr == null) return;

        var key = Key(other);
        int current = group != null ? group.sortingOrder : sr.sortingOrder;
        if (!_original.ContainsKey(key)) _original[key] = current;

        float line = transform.position.y + sortLineYOffset;
        float feetY = other.bounds.min.y;
        int order = feetY > line ? _sr.sortingOrder - 1 : _sr.sortingOrder + 1;

        if (group != null) group.sortingOrder = order;
        else sr.sortingOrder = order;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var key = Key(other);
        if (!_original.TryGetValue(key, out int original)) return;
        _original.Remove(key);

        if (IsHidingHere(other)) return;

        var group = other.GetComponentInParent<SortingGroup>();
        if (group != null) { group.sortingOrder = original; return; }
        var sr = other.GetComponentInParent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = original;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 p = transform.position + Vector3.up * sortLineYOffset;
        Gizmos.DrawLine(p + Vector3.left * 3f, p + Vector3.right * 3f);
    }
}
