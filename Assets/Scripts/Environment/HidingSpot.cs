using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using FrostGame.Health;

namespace FrostGame.Environment
{
    public class HidingSpot : MonoBehaviour, IDamageable
    {
        [Header("Rustle / Shudder Effect")]
        [SerializeField] Animator spotAnimator;
        [SerializeField] GrassProp grassProp;
        [SerializeField] float minRustleInterval = 2.0f;
        [SerializeField] float maxRustleInterval = 4.5f;

        [Header("Occupant Check")]
        [SerializeField] Collider2D spotCollider;
        [SerializeField] float exitDistance = 1f;

        [Header("Health / Durability")]
        [SerializeField] int health = 1;

        [Header("Sorting")]
        [SerializeField] SpriteRenderer spotRenderer;

        public bool IsOccupied { get; private set; }
        public bool IsDestroyed { get; private set; }
        public Transform Occupant { get; private set; }

        public event System.Action OnSpotDestroyed;

        Coroutine rustleRoutine;
        SortingGroup occupantGroup;
        SpriteRenderer occupantRenderer;
        int occupantOriginalOrder;

        void Awake()
        {
            if (spotCollider == null) spotCollider = GetComponent<Collider2D>();
        }

        public void SetOccupied(bool occupied, Transform occupant = null)
        {
            Debug.Log($"{name}: SetOccupied({occupied}, {occupant?.name})", this);
            if (IsDestroyed) return;

            if (occupied)
            {
                IsOccupied = true;
                if (occupant != null) HideOccupant(occupant);
                if (rustleRoutine == null)
                    rustleRoutine = StartCoroutine(RustleLoop());
            }
            else
            {
                if (occupant != null && Occupant != null && occupant != Occupant)
                    return;

                IsOccupied = false;
                RestoreOccupant();

                if (rustleRoutine != null)
                {
                    StopCoroutine(rustleRoutine);
                    rustleRoutine = null;
                }
            }
        }

        bool IsOccupantStillInside()
        {
            if (Occupant == null) return true;
            if (!Occupant.gameObject.activeInHierarchy) return false;

            if (spotCollider != null && spotCollider.OverlapPoint(Occupant.position))
                return true;

            Vector2 delta = Occupant.position - transform.position;
            return delta.sqrMagnitude <= exitDistance * exitDistance;
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (!IsOccupied || Occupant == null) return;

            if (other.transform == Occupant
                || other.transform.IsChildOf(Occupant)
                || Occupant.IsChildOf(other.transform))
            {
                SetOccupied(false, Occupant);
            }
        }

        void Update()
        {
            if (!IsOccupied || IsDestroyed) return;

            //Debug.Log($"{name}: occupant={Occupant?.name} inside={IsOccupantStillInside()}", this);

            if (!IsOccupantStillInside())
                SetOccupied(false, Occupant);
        }

        void HideOccupant(Transform occupant)
        {
            Occupant = occupant;
            occupantGroup = occupant.GetComponentInParent<SortingGroup>();
            occupantRenderer = occupantGroup == null ? occupant.GetComponentInParent<SpriteRenderer>() : null;
            if (spotRenderer == null) return;

            if (occupantGroup != null)
            {
                occupantOriginalOrder = occupantGroup.sortingOrder;
                occupantGroup.sortingOrder = spotRenderer.sortingOrder - 1;
            }
            else if (occupantRenderer != null)
            {
                occupantOriginalOrder = occupantRenderer.sortingOrder;
                occupantRenderer.sortingOrder = spotRenderer.sortingOrder - 1;
            }
        }

        void RestoreOccupant()
        {
            if (occupantGroup != null) occupantGroup.sortingOrder = occupantOriginalOrder;
            else if (occupantRenderer != null) occupantRenderer.sortingOrder = occupantOriginalOrder;
            occupantGroup = null;
            occupantRenderer = null;
            Occupant = null;
        }

        public void TakeDamage(int damage)
        {
            if (IsDestroyed) return;
            health -= damage;
            if (health <= 0) DestroySpot();
        }

        public void DestroySpot()
        {
            if (IsDestroyed) return;

            IsDestroyed = true;
            IsOccupied = false;

            if (rustleRoutine != null)
            {
                StopCoroutine(rustleRoutine);
                rustleRoutine = null;
            }
            if (spotAnimator != null) spotAnimator.ResetTrigger("Rustle");

            RestoreOccupant();
            OnSpotDestroyed?.Invoke();
            gameObject.SetActive(false);
        }

        IEnumerator RustleLoop()
        {
            while (IsOccupied && !IsDestroyed)
            {
                yield return new WaitForSeconds(Random.Range(minRustleInterval, maxRustleInterval));

                if (!IsOccupied || IsDestroyed || !IsOccupantStillInside()) break;

                if (grassProp != null) grassProp.Rustle();
                else if (spotAnimator != null) spotAnimator.SetTrigger("Rustle");
            }
            rustleRoutine = null;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.4f);
            Gizmos.DrawWireCube(transform.position, new Vector3(1.2f, 1.2f, 0));
        }
    }
}
