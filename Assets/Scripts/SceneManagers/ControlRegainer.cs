using UnityEngine;
using Unity.Cinemachine;

public class ControlRegainer : MonoBehaviour
{
    /// <summary>
    /// When the player enters the trigger, reassign the camera to follow the player and unlock input
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            // Find and assign the Cinemachine camera to follow the player
            CinemachineVirtualCameraBase vcam = FindFirstObjectByType<CinemachineVirtualCameraBase>();
            if (vcam != null)
            {
                vcam.Follow = player.transform;
            }

            // Enable all player movement
            InputController.Instance.UnlockPlayerInput();
            InputController.Instance.UnlockUIInput();
        }
    }

    private void OnDrawGizmos()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
    }
}
