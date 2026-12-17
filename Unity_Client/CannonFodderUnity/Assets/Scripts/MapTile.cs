using UnityEngine;
using UnityEngine.EventSystems;
public class MapTile : MonoBehaviour
{
    public int x;
    public int y;
    public GameManager gameManager;

    void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        gameManager.PlayerFiresAttack(x, y);

    }

    void OnMouseEnter()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        gameManager.UpdateMapPreview(x, y);
    }

    void OnMouseExit()
    {
        gameManager.ClearGhostPreview();
    }
}