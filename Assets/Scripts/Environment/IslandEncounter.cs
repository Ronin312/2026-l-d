using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using FrostGame.Enemies;

namespace FrostGame.Environment
{
    [RequireComponent(typeof(IslandZone))]
    public class IslandEncounter : MonoBehaviour
    {
        [System.Serializable]
        public class EnemyWave
        {
            public List<EnemyBase> enemies = new List<EnemyBase>();
            public float delayBeforeWave = 0.5f;
        }

        [Header("Waves")] [SerializeField] private List<EnemyWave> waves = new List<EnemyWave>();
        
        /*
        Might be redundant I know, since Nexreon already made invisible walls around the islands
        Ill still add it in case we ever figure out a way to move island to island that doesnt need the
        invis walls
        */
        [Header("Lock Settings")] [SerializeField]
        private bool lockIslandDuringFight = true;

        private IslandZone zone;
        private EdgeCollider2D lockBarrier;
        private int currentWaveIndex = -1;
        private int aliveInCurrentWave = 0;
        bool encounterStarted = false;
        bool encounterCleared = false;
        void Awake()
        {
            zone = GetComponent<IslandZone>();
            SetupLockBarrier();
            HideAllPreplacedEnemies();
        }

        void SetupLockBarrier()
        {
            PolygonCollider2D poly = GetComponent<PolygonCollider2D>();
            if (poly == null) return;
            
            GameObject barrierObj = new GameObject("IslandLockBarrier");
            barrierObj.transform.SetParent(transform,false);
            barrierObj.layer = gameObject.layer;
            
            lockBarrier = barrierObj.AddComponent<EdgeCollider2D>();
            lockBarrier.isTrigger = false;

            Vector2[] polyPoints = poly.GetPath(0);
            Vector2[] loopPoints = new Vector2[polyPoints.Length + 1];
            polyPoints.CopyTo(loopPoints, 0);
            loopPoints[polyPoints.Length] = polyPoints[0];
            
            lockBarrier.points = loopPoints;
            lockBarrier.enabled = false;
        }

        void HideAllPreplacedEnemies()
        {
            foreach (var wave in waves)
            {
                foreach (var enemy in wave.enemies)
                {
                    if(enemy != null)
                        enemy.gameObject.SetActive(false);
                }
            }
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (encounterStarted || encounterCleared || waves.Count == 0) return;
            if (!other.CompareTag("Player")) return;
            StartEncounter();
        }

        void StartEncounter()
        {
            encounterStarted = true;
            if (lockIslandDuringFight && lockBarrier != null)
                lockBarrier.enabled = true;
            StartCoroutine(SpawnNextWave());
        }

        IEnumerator SpawnNextWave()
        {
            currentWaveIndex++;
            if(currentWaveIndex >= waves.Count)
            {
                CompleteEncounter();
                yield break;
            }
            EnemyWave wave = waves[currentWaveIndex];
            if(wave.delayBeforeWave >0)
                yield return new WaitForSeconds(wave.delayBeforeWave);
            aliveInCurrentWave = 0;
            foreach (var enemy in wave.enemies)
            {
                if (enemy == null) continue;
                enemy.SetAssignedIsland(zone);
                enemy.DiedAction += OnWaveEnemyDied;
                enemy.gameObject.SetActive(true);
                enemy.BeginSpawn();
                aliveInCurrentWave++;
            }
            
            if(aliveInCurrentWave ==0)
                StartCoroutine(SpawnNextWave());
        }

        void OnWaveEnemyDied(EnemyBase enemy)
        {
            enemy.DiedAction -= OnWaveEnemyDied;
            aliveInCurrentWave--;
            
            if(aliveInCurrentWave <= 0)
                StartCoroutine(SpawnNextWave());
        }

        void CompleteEncounter()
        {
            encounterCleared = true;
            if (lockBarrier != null)
                lockBarrier.enabled = false;
        }
    }   
}
