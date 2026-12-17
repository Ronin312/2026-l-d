using UnityEngine;
using UnityEngine.AI;
namespace FrostGame.Skills
{
    ///<summary>
    /// the skill base on NavMesh, if player is not on NavMesh
    /// after skill ends, he will be moved to the nearest point on NavMesh,
    /// if there is no point on NavMesh in range of 1 unit,
    /// player will be moved to the position where he started the skill and will take damage
    /// so navmest surface is needed, without it, the skill will not work properly
    ///</summary>
    public class DashSkillWallWalker : DashSkill
    {
        [SerializeField] LayerMask disableWallLayer;
        [SerializeField] Collider2D playerCollider;
        [SerializeField] Health.Health playerHealth;
        [SerializeField] int damage = 10;
        LayerMask originalLayerMask;
        Vector3 startPos;

        private void Awake()
        {
            originalLayerMask = playerCollider.forceReceiveLayers;

        }

        protected override void Activate()
        {
            base.Activate();
            playerCollider.forceReceiveLayers = disableWallLayer;
            startPos = playerCollider.transform.position;
        }

        protected override void Disactivate()
        {
            if (NavMesh.SamplePosition(playerCollider.transform.position, out NavMeshHit hit, 1, NavMesh.AllAreas))
            {
                playerCollider.transform.position = hit.position; // Zwraca najbliższy punkt na NavMesh
            }
            else
            {
                playerCollider.transform.position = startPos;
                playerHealth.TakeDamage(damage);
            }

            playerCollider.forceReceiveLayers = originalLayerMask;
            base.Disactivate();
        }

    }
}
