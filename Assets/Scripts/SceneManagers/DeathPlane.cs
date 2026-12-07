using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class DeathPlane : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        HandlePlayerDeath();
    }

    /// <summary>
    /// The camera stops following the player, waits 1 second, then respawns the player at the last checkpoint
    /// </summary>
    /// <returns></returns>
    private void HandlePlayerDeath()
    {
        // Stop camera from following player
        CinemachineVirtualCameraBase vcam = FindFirstObjectByType<CinemachineVirtualCameraBase>();
        if (vcam != null)
        {
            vcam.Follow = null;
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        HealthBar healthBar = player?.GetComponent<HealthBar>();
        if (player != null && healthBar != null)
        {
            healthBar.TakeDamage(healthBar.CurrentHealth); // Reduce health to 0
        }
    }

    private void OnDrawGizmos()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
    }
}
