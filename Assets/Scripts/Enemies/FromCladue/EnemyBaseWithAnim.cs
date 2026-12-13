using FrostGame.Enemies;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

namespace FrostGame.Enemies
{
    public abstract class EnemyBaseWithAnim : EnemyBase
    {
        [SerializeField] protected Animator anim;
        [SerializeField] protected string idleAnimName = "Idle";
        [SerializeField] protected string moveAnimName = "Move";
        [SerializeField] protected string attackAnimName = "Attack";
        [SerializeField] protected string dieAnimName = "Death";
        [SerializeField] protected string spawnAnimName = "Spawn";
        [SerializeField] protected float spawnDuration = 0.4f;
        protected Collider2D col;

        public override void BeginSpawn()
        {
            StartCoroutine(SpawnRoutine());
        }

        IEnumerator SpawnRoutine()
        {
            isSpawning = true;
            if (col != null) col.enabled = false;
            if (anim != null && !string.IsNullOrEmpty(spawnAnimName)) 
                anim.Play(spawnAnimName);
            yield return new WaitForSeconds(spawnDuration);
            if(col!=null) col.enabled = true;
            isSpawning = false;
        } 
        
        protected override void Awake()
        {
            base.Awake();
            col = GetComponent<Collider2D>();
            offset = new Vector3(col.offset.x, col.offset.y, 0);
            if(anim == null)
            {
                anim = GetComponent<Animator>();
            }
            DiedAction += DieAnimation;
        }

        protected virtual void DieAnimation(EnemyBase @base)
        {
            anim.speed = 1f;
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            col.enabled = false;
            anim.Play(dieAnimName);

        }

    }
}
