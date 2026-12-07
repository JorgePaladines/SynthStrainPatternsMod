using System;
using System.Collections.Generic;
using UnityEngine;

public class TrapActivator : MonoBehaviour
{
    [SerializeField] private bool inverseTrapLogic = false;
    [SerializeField] private GameObject[] trapTriggers;
    [SerializeField] private GameObject objectToDestroy;
    private List<HealthBar> healthBars = new List<HealthBar>();
    private SpriteRenderer[] childrenSpriteRenderers;
    private BoxCollider2D boxCollider;
    private int destroyedTriggersCount = 0;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        childrenSpriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        foreach (var child in childrenSpriteRenderers)
        {
            child.enabled = inverseTrapLogic;
        }

        foreach (GameObject triggerObject in trapTriggers)
        {
            HealthBar hb = triggerObject.GetComponent<HealthBar>();
            healthBars.Add(hb);
            hb.EntityDeath += OnTrapTriggerDestroyed;
        }

        boxCollider.enabled = inverseTrapLogic;
    }
    void OnTrapTriggerDestroyed(object sender, EventArgs e)
    {
        ++destroyedTriggersCount;

        if (destroyedTriggersCount == trapTriggers.Length)
        {
            ActivateTrap();
        }
    }

    public void ActivateTrap()
    {
        foreach (SpriteRenderer sr in childrenSpriteRenderers)
        {
            sr.enabled = !inverseTrapLogic;
        }
        boxCollider.enabled = !inverseTrapLogic;
        if (objectToDestroy != null)
        {
            Destroy(objectToDestroy);
        }
    }
}
