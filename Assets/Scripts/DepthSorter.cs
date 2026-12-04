using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DepthSorter2D : MonoBehaviour
{
    [Tooltip("Offset added to the sort order. Higher = drawn in front at the same Y.")]
    public int orderOffset = 0;

    [Tooltip("Converts world Y into an integer sorting order.")]
    public int precisionMultiplier = 100;

    [Tooltip("Local Y offset of the 'feet' / base used for sorting. Use this if the pivot isn't at the bottom.")]
    public float sortPointYOffset = 0f;

    [Tooltip("Set true for objects that never move (grass, rocks) so it only runs once.")]
    public bool isStatic = false;

    private SpriteRenderer _sr;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        UpdateOrder();
    }

    void LateUpdate()
    {
        if (!isStatic) UpdateOrder();
    }

    void UpdateOrder()
    {
        float y = transform.position.y + sortPointYOffset;
        _sr.sortingOrder = Mathf.RoundToInt(-y * precisionMultiplier) + orderOffset;
    }
}
