using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class GrassProp : MonoBehaviour
{
    public enum GrassVariant
    {
        Variant1 = 0,
        Variant2 = 1,
        Variant3 = 2
    }

    [Header("Static Sprite Variants (3)")]
    public Sprite[] variantSprites = new Sprite[3];
    public GrassVariant variant = GrassVariant.Variant1;

    [Header("Animated Tall Grass (Separate Asset)")]
    [Tooltip("If true, switches to the tall-grass animation when an enemy is behind this grass.")]
    public bool playAnimationWhenEnemyBehind = false;

    [Tooltip("Animator component on this GameObject (or child). Added automatically if left empty.")]
    public Animator animator;

    [Tooltip("Animator Controller from your separate animated grass asset.")]
    public RuntimeAnimatorController tallGrassController;

    [Tooltip("Optional bool parameter in the controller. Leave blank to play the state directly.")]
    public string animatorBoolName = "";

    [Tooltip("State name inside the tall-grass Animator Controller.")]
    public string rustleStateName = "TallGrassRustle";

    [Tooltip("Tag used to identify enemies entering the grass trigger.")]
    public string enemyTag = "Enemy";

    private SpriteRenderer _sr;
    private RuntimeAnimatorController _defaultController;
    private int _enemiesInRange;
    private bool _isPlayingRustle;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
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
        {
            System.Array.Resize(ref variantSprites, 3);
        }
        if (!_isPlayingRustle)
        {
            ApplyStaticVariant();
        }
    }

    public void ApplyStaticVariant()
    {
        if (_sr == null || variantSprites == null || variantSprites.Length == 0) return;

        int index = Mathf.Clamp((int)variant, 0, variantSprites.Length - 1);
        if (variantSprites[index] != null)
        {
            _sr.sprite = variantSprites[index];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!playAnimationWhenEnemyBehind) return;
        if (!other.CompareTag(enemyTag)) return;

        if (other.transform.position.y >= transform.position.y)
        {
            _enemiesInRange++;
            StartRustleAnimation();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(enemyTag)) return;

        _enemiesInRange = Mathf.Max(0, _enemiesInRange - 1);
        if (_enemiesInRange == 0)
        {
            StopRustleAnimation();
        }
    }

    private void StartRustleAnimation()
    {
        if (tallGrassController == null) return;

        if (animator == null)
        {
            animator = gameObject.AddComponent<Animator>();
        }

        _isPlayingRustle = true;
        animator.enabled = true;
        animator.runtimeAnimatorController = tallGrassController;

        if (!string.IsNullOrEmpty(animatorBoolName))
        {
            animator.SetBool(animatorBoolName, true);
        }

        if (!string.IsNullOrEmpty(rustleStateName))
        {
            animator.Play(rustleStateName, 0, 0f);
        }
    }

    private void StopRustleAnimation()
    {
        _isPlayingRustle = false;

        if (animator != null)
        {
            if (!string.IsNullOrEmpty(animatorBoolName))
            {
                animator.SetBool(animatorBoolName, false);
            }
            animator.runtimeAnimatorController = _defaultController;
            animator.enabled = false;
        }

        ApplyStaticVariant();
    }
}
