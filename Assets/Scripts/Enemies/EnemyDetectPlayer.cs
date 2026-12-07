using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyDetectPlayer : MonoBehaviour
{
    public EventHandler PlayerDetected;
    public EventHandler PlayerLost;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player entered the trigger
        if (other.CompareTag("Player"))
        {
            PlayerDetected?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player exited the trigger
        if (other.CompareTag("Player"))
        {
            PlayerLost?.Invoke(this, EventArgs.Empty);
        }
    }
}
