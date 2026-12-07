using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class GrassProp : MonoBehaviour
{
    readonly Dictionary<Collider2D, Vector2> _lastPos = new Dictionary<Collider2D, Vector2>();
    public enum GrassVariant { Variant1 = 0, Variant2 = 1, Variant3 = 2 }

    [Header("Static Sprite Variants (3)")]
    public Sprite[] variantSprites = new Sprite[3];
    public GrassVariant variant = GrassVariant.Variant1;

    [SerializeField] float feetInset = 0f;
    Collider2D _grassCol;

    [Header("Walk-Through Rustle")]
    [SerializeField] LayerMask enemyLayers;
    [SerializeField] float touchCooldown = 0.6f;
    [SerializeField] float minMoveSpeed = 0.1f;

    [Header("Rustle Animation")]
    public Animator animator;
    public RuntimeAnimatorController tallGrassController;
    [Tooltip("State name inside the tall-grass controller.")]
    public string rustleStateName = "TallGrassRustling";
    [Tooltip("Used if the state length can't be read.")]
    public float fallbackDuration = 0.5f;

    private SpriteRenderer _sr;
    private RuntimeAnimatorController _defaultController;
    private Coroutine _rustle;

    float _nextTouchTime;

    bool IsWalker(Collider2D c)
    {
        return c.CompareTag("Player") || (enemyLayers.value & (1 << c.gameObject.layer)) != 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var rb = other.attachedRigidbody;
        Debug.Log($"Grass touched by {other.name} | tag={other.tag} | layer={LayerMask.LayerToName(other.gameObject.layer)} | walker={IsWalker(other)} | speed={(rb ? rb.linearVelocity.magnitude : -1f)}", this);
        TryTouchRustle(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryTouchRustle(other);
    }

    bool IsMoving(Collider2D c)
    {
        Vector2 pos = c.transform.position;
        bool moved = _lastPos.TryGetValue(c, out var last)
                     && (pos - last).sqrMagnitude > 0.00001f;
        _lastPos[c] = pos;
        return moved;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        _lastPos.Remove(other);
    }

    void TryTouchRustle(Collider2D other)
    {
        if (!IsWalker(other)) return;

        // Feet = bottom centre of the walker's collider
        Vector2 feet = new Vector2(other.bounds.center.x, other.bounds.min.y + feetInset);
        if (_grassCol != null && !_grassCol.OverlapPoint(feet)) return;

        bool moving = IsMoving(other);
        if (!moving) return;
        if (Time.time < _nextTouchTime) return;
        if (_rustle != null) return;

        _nextTouchTime = Time.time + touchCooldown;
        Rustle();
    }

    void Awake()
    {
        _grassCol = GetComponent<Collider2D>();
        _sr = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        if (animator != null)
        {
            _defaultController = animator.runtimeAnimatorController;
            animator.enabled = false;
        }
        ApplyStaticVariant();
    }

    void OnValidate()
    {
        if (_sr == null) _sr = GetComponent<SpriteRenderer>();
        if (variantSprites != null && variantSprites.Length != 3)
            System.Array.Resize(ref variantSprites, 3);
        if (_rustle == null) ApplyStaticVariant();
    }

    public void ApplyStaticVariant()
    {
        if (_sr == null || variantSprites == null || variantSprites.Length == 0) return;
        int index = Mathf.Clamp((int)variant, 0, variantSprites.Length - 1);
        if (variantSprites[index] != null) _sr.sprite = variantSprites[index];
    }

    public void Rustle()
    {
        if (animator == null || tallGrassController == null) return;
        if (_rustle != null) StopCoroutine(_rustle);
        _rustle = StartCoroutine(RustleRoutine());
    }

    IEnumerator RustleRoutine()
    {
        animator.enabled = true;
        animator.runtimeAnimatorController = tallGrassController;
        animator.Rebind();
        yield return null;                      // let the controller initialise
        animator.Play(rustleStateName, 0, 0f);

        yield return null;
        float length = animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(length > 0f ? length : fallbackDuration);

        StopRustle();
    }

    public void StopRustle()
    {
        if (_rustle != null) { StopCoroutine(_rustle); _rustle = null; }
        if (animator != null)
        {
            animator.runtimeAnimatorController = _defaultController;
            animator.enabled = false;
        }
        ApplyStaticVariant();
    }

    void OnDisable()
    {
        StopRustle();
    }

}
