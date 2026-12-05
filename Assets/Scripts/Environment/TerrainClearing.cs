using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Environment
{
    public class TerrainClearing:MonoBehaviour
    {
        [Header("Target Tilemaps")] 
        [SerializeField] Tilemap Snow;
        [SerializeField] Tilemap Grass;
    
        [Header("Replacement(Optional)")]
        [SerializeField] TileBase cutGrassTileBase;
    
        [Header("FX")]
        [SerializeField] GameObject snowPuffPrefab;
        [SerializeField] GameObject grassLeavesPuffPrefab;

        public void ClearTerrainAt(Vector2 position, float radius)
        {
            Vector3Int centerCell = Snow.WorldToCell(position);
            int cellRadius = Mathf.CeilToInt(radius / Snow.cellSize.x);
            for (int x = -cellRadius; x <= cellRadius; x++)
            {
                for (int y = -cellRadius; y <= cellRadius; y++)
                {
                    Vector3Int cellPos = new Vector3Int(centerCell.x + x, centerCell.y + y, 0);
                    Vector3 cellWorldPos = Snow.GetCellCenterWorld(cellPos);
                    if (Vector3.Distance(position, cellWorldPos) < radius+0.7f)
                    {
                        if (Snow != null && Snow.HasTile(cellPos))
                        {
                            Snow.SetTile(cellPos, null); // Erases snow, revealing dirt/ice underneath
                            if (snowPuffPrefab != null)
                                Instantiate(snowPuffPrefab, cellWorldPos, Quaternion.identity);
                        }
                        if (Grass != null && Grass.HasTile(cellPos)) {
                            if (cutGrassTileBase != null)
                            {
                                Grass.SetTile(cellPos, cutGrassTileBase);
                            }
                            else
                            {
                                Grass.SetTile(cellPos, null);
                            }
                            if(grassLeavesPuffPrefab != null)
                                Instantiate(grassLeavesPuffPrefab, cellWorldPos, Quaternion.identity);
                        }
                    }
                }
            }
        }
    }
}
