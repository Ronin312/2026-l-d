using UnityEngine;
using System.Collections.Generic;
using FrostGame.Environment;

namespace ForstGame.Environment
{
    public class IslandZoneGenerator : MonoBehaviour
    {
        [SerializeField] private CompositeCollider2D sourceComposite;
        [SerializeField] Transform parentForIslands;

        [ContextMenu("Generate Island Zones")]
        public void GenerateIslandZones()
        {
            if (sourceComposite == null)
                sourceComposite = GetComponent<CompositeCollider2D>();
            if (sourceComposite == null)
            {
                Debug.LogError("Assign CompositeCollider2D to IslandZones Inspector window");
                return;
            }
            
            sourceComposite.geometryType = CompositeCollider2D.GeometryType.Polygons;
            sourceComposite.GenerateGeometry();
            
            Transform container = parentForIslands !=null ? parentForIslands : transform;
            List<Vector2> pathPoints = new List<Vector2>();

            for (int i = 0; i < sourceComposite.pathCount; i++)
            {
                pathPoints.Clear();
                sourceComposite.GetPath(i, pathPoints);

                if (pathPoints.Count < 3) continue;

                GameObject islandObj = new GameObject($"IslandZone_{i + 1}");
                islandObj.transform.SetParent(container, false);
                islandObj.transform.position = sourceComposite.transform.position;
                
                PolygonCollider2D poly = islandObj.AddComponent<PolygonCollider2D>();
                poly.isTrigger = true;
                poly.pathCount = 1;
                poly.SetPath(0, pathPoints);

                islandObj.AddComponent<IslandZone>();
            }
            
            Debug.Log($"Generated {sourceComposite.pathCount} IslandZone objects.");
        }
    }
  
}

