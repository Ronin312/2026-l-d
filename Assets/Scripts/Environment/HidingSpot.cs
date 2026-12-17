using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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

        public bool IsOccupied => _occupants.Count > 0;
        public bool IsDestroyed { get; private set; }
        public IReadOnlyCollection<Transform> Occupants => _occupants;

        public event System.Action OnSpotDestroyed;

        private readonly HashSet<Transform> _occupants = new HashSet<Transform>();
        private readonly List<Transform> _toRemove = new List<Transform>();
        private Coroutine _rustleRoutine;

        void Awake()
        {
            if (spotCollider == null) spotCollider = GetComponent<Collider2D>();
        }

        public bool IsHiding(Transform target)
        {
            if (target == null || _occupants.Count == 0) return false;
            foreach (var occ in _occupants)
            {
                if (occ != null && (target == occ || target.IsChildOf(occ) || occ.IsChildOf(target)))
                    return true;
            }
            return false;
        }

        public void SetOccupied(bool occupied, Transform occupant = null)
        {
            if (IsDestroyed || occupant == null) return;

            if (occupied)
            {
                _occupants.Add(occupant);
                if (_rustleRoutine == null)
                    _rustleRoutine = StartCoroutine(RustleLoop());
            }
            else
            {
                _occupants.Remove(occupant);
                if (_occupants.Count == 0 && _rustleRoutine != null)
                {
                    StopCoroutine(_rustleRoutine);
                    _rustleRoutine = null;
                }
            }
        }

        bool IsOccupantStillInside(Transform occ)
        {
            if (occ == null || !occ.gameObject.activeInHierarchy) return false;

            if (spotCollider != null && spotCollider.OverlapPoint(occ.position))
                return true;

            Vector2 delta = occ.position - transform.position;
            return delta.sqrMagnitude <= exitDistance * exitDistance;
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (_occupants.Count == 0) return;

            _toRemove.Clear();
            foreach (var occ in _occupants)
            {
                if (occ == null || other.transform == occ || other.transform.IsChildOf(occ) || occ.IsChildOf(other.transform))
                    _toRemove.Add(occ);
            }

            foreach (var occ in _toRemove)
                SetOccupied(false, occ);
        }

        void Update()
        {
            if (_occupants.Count == 0 || IsDestroyed) return;

            _toRemove.Clear();
            foreach (var occ in _occupants)
            {
                if (!IsOccupantStillInside(occ))
                    _toRemove.Add(occ);
            }

            foreach (var occ in _toRemove)
                SetOccupied(false, occ);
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
            _occupants.Clear();

            if (_rustleRoutine != null)
            {
                StopCoroutine(_rustleRoutine);
                _rustleRoutine = null;
            }
            if (spotAnimator != null) spotAnimator.ResetTrigger("Rustle");

            OnSpotDestroyed?.Invoke();
            gameObject.SetActive(false);
        }

        IEnumerator RustleLoop()
        {
            while (_occupants.Count > 0 && !IsDestroyed)
            {
                yield return new WaitForSeconds(Random.Range(minRustleInterval, maxRustleInterval));

                if (_occupants.Count == 0 || IsDestroyed) break;

                if (grassProp != null) grassProp.Rustle();
                else if (spotAnimator != null) spotAnimator.SetTrigger("Rustle");
            }
            _rustleRoutine = null;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.4f);
            Gizmos.DrawWireCube(transform.position, new Vector3(1.2f, 1.2f, 0));
        }
    }
}
