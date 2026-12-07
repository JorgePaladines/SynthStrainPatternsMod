using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Holds events to be called for a specific scene, with an optional delay
/// </summary>
public class EventsForScene : MonoBehaviour
{
    [field: SerializeField] public UnityEvent eventsForScene { get; private set; }
    [field: SerializeField] public float eventsCallDelay { get; private set; } = 0f;
}
