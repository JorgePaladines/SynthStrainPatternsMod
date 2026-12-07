using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private bool isInitialCheckpoint = false; // First checkpoint in the scene
    public bool IsInitialCheckpoint => isInitialCheckpoint;

    /// <summary>
    /// Handles player entering the checkpoint trigger
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        RegisterCheckpoint();
    }

    /// <summary>
    /// Registers checkpoint with the SceneManager
    /// </summary>
    public void RegisterCheckpoint()
    {
        SceneManager.Instance?.SetCheckpoint(transform.position);
    }

    /// <summary>
    /// Draws checkpoint gizmo in editor
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = isInitialCheckpoint ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, transform.position + Vector3.down * 0.5f);

        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;

        Gizmos.color = isInitialCheckpoint ? Color.green : Color.yellow;
        Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
    }
}
