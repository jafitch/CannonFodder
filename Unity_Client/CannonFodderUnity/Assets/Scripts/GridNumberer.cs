using UnityEngine;

public class GridNumberer : MonoBehaviour
{
    [Header("Grid Settings")]
    public float tileSize = 1f;

    public Transform bottomLeftOceanTile;
    public Transform bottomLeftMapTile;

    [ContextMenu("1. Auto-Number Ocean Tiles")]
    public void NumberOceanTiles()
    {
        if (bottomLeftOceanTile == null) return;

        // FindObjectsOfType searches the entire scene, ignoring folders
        OceanTile[] tiles = FindObjectsOfType<OceanTile>();
        foreach (OceanTile tile in tiles)
        {
            tile.x = Mathf.RoundToInt((tile.transform.position.x - bottomLeftOceanTile.position.x) / tileSize);
            tile.y = Mathf.RoundToInt((tile.transform.position.z - bottomLeftOceanTile.position.z) / tileSize);
        }
        Debug.Log($"Numbered {tiles.Length} Ocean tiles!");
    }

    [ContextMenu("2. Auto-Number Map Tiles")]
    public void NumberMapTiles()
    {
        if (bottomLeftMapTile == null) return;

        // FindObjectsOfType searches the entire scene, ignoring folders
        MapTile[] tiles = FindObjectsOfType<MapTile>();
        foreach (MapTile tile in tiles)
        {
            tile.x = Mathf.RoundToInt((tile.transform.position.x - bottomLeftMapTile.position.x) / tileSize);
            tile.y = Mathf.RoundToInt((tile.transform.position.z - bottomLeftMapTile.position.z) / tileSize);
        }
        Debug.Log($"Numbered {tiles.Length} Map tiles!");
    }
}