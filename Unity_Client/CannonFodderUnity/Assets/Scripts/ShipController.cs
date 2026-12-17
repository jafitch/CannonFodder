using UnityEngine;

public class ShipController : MonoBehaviour
{
    // Call this method whenever the player rotates the ship during placement
    public void SetOrientation(bool horizontal)
    {
        if (horizontal)
        {
            // X=90 lays it flat. Z=-90 (or 90) spins it sideways.
            transform.rotation = Quaternion.Euler(90, 0, -90);
        }
        else
        {
            // X=90 lays it flat. Z=0 keeps it pointing up/down.
            transform.rotation = Quaternion.Euler(90, 0, 0);
        }
    }
}