using UnityEngine;
using Unity.Cinemachine;

public class CancelPlayerFollow : MonoBehaviour
{
    /// <summary>
    /// Stops the Cinemachine camera from following the player
    /// </summary>
    public void StopCameraFollowPlayer()
    {
        // Stop camera from following player
        CinemachineVirtualCameraBase vcam = FindFirstObjectByType<CinemachineVirtualCameraBase>();
        if (vcam != null)
        {
            vcam.Follow = null;
        }
    }
}
