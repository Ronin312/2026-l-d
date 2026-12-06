using FrostGame.Enemies;
using Unity.VisualScripting;
using UnityEngine;

namespace FrostGame.Enemies
{
    public abstract class EnemyBaseWithAnim : EnemyBase
    {
        [SerializeField]
        protected Animator anim;

        [SerializeField]
        protected string idleAnimName = "Idle";
        [SerializeField]
        protected string moveAnimName = "Move";
        [SerializeField]
        protected string attackAnimName = "Attack";
        [SerializeField]
        protected string dieAnimName = "Death";
        protected Collider2D col;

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
