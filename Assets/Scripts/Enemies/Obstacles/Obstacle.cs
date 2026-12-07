using UnityEngine;

public class Obstacle : Enemy
{
    [SerializeField] private ParticleSystem destroyEffect;
    [SerializeField] private GameObject destroyedSpawnPoint;

    protected override void Start()
    {

    }

    protected override void Update()
    {

    }

    protected override void OnDrawGizmos()
    {
        
    }

    public override void OnDeath()
    {
        if (destroyEffect != null)
        {
            ParticleSystem instance = Instantiate(destroyEffect, destroyedSpawnPoint.transform.position, Quaternion.Euler(destroyedSpawnPoint.transform.rotation.x, 90, -90));
            Destroy(instance.gameObject, instance.main.duration + instance.main.startLifetime.constantMax);
        }
        Destroy(gameObject);
    }
}
