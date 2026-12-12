using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

namespace FrostGame.Environment
{
    public class IslandZone :  MonoBehaviour
    {
        public static readonly List<IslandZone> AllZones = new List<IslandZone>();
        private Collider2D zoneCollider;
        readonly List<HidingSpot> spotsOnIsland = new List<HidingSpot>();
        public IReadOnlyList<HidingSpot> HidingSpots => spotsOnIsland;
        
        void Awake()
        {
            zoneCollider = GetComponent<Collider2D>();
            zoneCollider.isTrigger = true;
            if(!AllZones.Contains(this))
                AllZones.Add(this);
            RefreshHidingSpots();
        }

        void OnDestroy()
        {
            AllZones.Remove(this);
        }
        
        public void RefreshHidingSpots()
        {
            spotsOnIsland.Clear();
            var allSpots = FindObjectsOfType<HidingSpot>();
            foreach (var spot in allSpots)
            {
                if (spot != null && ContainsPosition(spot.transform.position))
                {
                    spotsOnIsland.Add(spot);
                }
            }
        }

        public bool ContainsPosition(Vector2 worldPosition)
        {
            return zoneCollider != null && zoneCollider.OverlapPoint(worldPosition);
        }

        public static IslandZone FindZoneAt(Vector2 worldPosition)
        {
            foreach (var zone in AllZones)
            {
                if (zone != null && zone.ContainsPosition(worldPosition))
                    return zone;
            }
            return null;
        }

        public Vector2 ClampPosition(Vector2 worldPosition)
        {
            if (zoneCollider == null) return worldPosition;
            return zoneCollider.ClosestPoint(worldPosition);
        }

        void OnDrawGizmos()
        {
            var col = GetComponent<Collider2D>();
            if (col == null) return;
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
        }
    }
}