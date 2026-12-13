using System;
using System.Collections;
using UnityEngine;
using FrostGame.Health;
using UnityEditor;
using FrostGame.Environment;

namespace FrostGame.Enemies
{
    /// <summary>
    /// Bazowa klasa wroga: HP, śmierć, obrażenia od kontaktu, ruch i znajdowanie gracza.
    /// Wymaga Rigidbody2D (Dynamic, Gravity Scale 0). Gracz musi mieć tag "Player".
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        [SerializeField] protected EnemyData data;

        [Header("Island Isolation")] [SerializeField] protected bool requirePlayerOnSameIsland = true;
        [SerializeField] protected IslandZone assignedIsland;
        
        protected Rigidbody2D rb;
        protected SpriteRenderer[] sprite;
        public static Transform target;
        public static bool targetSet = false;
        protected int currentHealth;
        protected bool isDead;
        protected bool isSpawning;
        
        Vector2 desiredVelocity;
        float nextContactTime;
        Color tint = Color.white;

        public event Action<EnemyBase> DiedAction;

        public bool IsDead => isDead;

        protected float DistanceToTarget =>
            target != null ? Vector2.Distance(rb.position+offset2d, target.position) : float.MaxValue;

        protected Vector2 DirectionToTarget =>
            target != null ? ((Vector2)target.position - (rb.position+ offset2d)).normalized : Vector2.zero;

        public float destroyDelay = 2f;
        protected Vector3 offset = Vector3.zero;
        protected Vector2 offset2d = Vector2.zero;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sprite = GetComponentsInChildren<SpriteRenderer>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            currentHealth = data.maxHealth;
        }

        protected virtual void Start()
        {
            if(assignedIsland == null)
                assignedIsland = IslandZone.FindZoneAt(transform.position);
            
            if (target == null && !targetSet)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                    targetSet = true;
                }

            }
            offset2d = offset;
        }

        protected bool IsTargetOnSameIsland()
        {
            if (!requirePlayerOnSameIsland||assignedIsland == null) return true;
            return target != null && assignedIsland.ContainsPosition(target.position);
        }
        
        void Update()
        {
            if (isDead||isSpawning) return;
            desiredVelocity = Vector2.zero;
            Tick();
        }

        void FixedUpdate()
        {
            if (isDead || isSpawning || desiredVelocity == Vector2.zero) return;

            Vector2 nextPos = rb.position + desiredVelocity * Time.fixedDeltaTime;
            if(assignedIsland != null && !assignedIsland.ContainsPosition(nextPos))
                nextPos = assignedIsland.ClampPosition(nextPos);
            rb.MovePosition(nextPos);
        }

        /// <summary>Logika wroga, wywoływana co klatkę. Ruch zleca się przez Move().</summary>
        protected abstract void Tick();

        protected void Move(Vector2 direction, float speed)
        {
            desiredVelocity = direction.normalized * speed;
        }

        /// <summary>Sprawdza, czy tarcza (ShieldBuff) pochłonęła trafienie.</summary>
        protected bool TryAbsorb()
        {
            if (TryGetComponent(out ShieldBuff shield) && shield.Absorb())
            {
                Flash();
                return true;
            }
            return false;
        }

        public virtual void TakeDamage(int amount)
        {
            if (isDead || isSpawning) return;
            if (TryAbsorb()) return;
            currentHealth -= amount;
            Flash();
            if (currentHealth <= 0) Die();
        }

        protected virtual void Die()
        {
            if (isDead) return;
            isDead = true;
            DiedAction?.Invoke(this);
            DestroyOb();
        }

        public void SetAssignedIsland(IslandZone island)
        {
            assignedIsland = island;
        }

        public virtual void BeginSpawn()
        {
            isSpawning = false;
        }
        
        private void  DestroyOb()
        {
            Destroy(gameObject, destroyDelay);
        }

        protected void SetTint(Color color)
        {
            tint = color;
            if (sprite.Length != 0)
            {
                for(int i = 0; i < sprite.Length; i++)
                {
                    sprite[i].color = color;
                }
            }
        }

        protected void Flash()
        {
            if (sprite.Length != 0 && gameObject.activeInHierarchy) StartCoroutine(FlashRoutine());
        }

        IEnumerator FlashRoutine()
        {
            for(int i = 0; i < sprite.Length; i++)
            {
                sprite[i].color = Color.red;
            }
            yield return new WaitForSeconds(0.08f);
            if (sprite.Length != 0)
            {
                for(int i = 0; i < sprite.Length; i++)
                {
                    sprite[i].color = tint;
                }
            }
        }

        void OnCollisionStay2D(Collision2D collision)
        {
            if (isDead || isSpawning || data.contactDamage <= 0 || Time.time < nextContactTime) return;
            if (!collision.collider.CompareTag("Player")) return;

            var damageable = collision.collider.GetComponentInParent<IDamageable>();
            if (damageable == null) return;

            damageable.TakeDamage(data.contactDamage);
            nextContactTime = Time.time + data.contactCooldown;
        }
    }
}
