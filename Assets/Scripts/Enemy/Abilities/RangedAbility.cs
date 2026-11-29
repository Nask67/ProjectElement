using UnityEngine;

public class RangedAbility : EnemyAbility
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float damage = 10f;

    protected override void Execute()
    {
        if (projectilePrefab == null || firePoint == null || target == null) return;

        Vector3 direction = (target.position - firePoint.position).normalized;

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));

        if (projectile.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(direction * projectileSpeed, ForceMode.Impulse);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent(out PlayerHealth playerHealth))
        {
            playerHealth.TakeElementDamage(damage,abilityElement);  
        }
    }
}
