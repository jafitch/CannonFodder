using UnityEngine;
using UnityEngine.EventSystems;
public class OceanTile : MonoBehaviour
{
    public int x;
    public int y;
    public GameManager gameManager;

    void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        gameManager.OceanTileClicked(x, y);
    }

    // Triggers when the mouse enters the tile's collider
    void OnMouseEnter()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        gameManager.UpdateGhostPreview(x, y);
    }

    // Triggers when the mouse leaves
    void OnMouseExit()
    {
        gameManager.ClearGhostPreview();
    }
}