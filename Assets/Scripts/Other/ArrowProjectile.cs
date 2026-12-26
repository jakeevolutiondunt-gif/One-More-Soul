using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    private float speed;
    private int damage;
    private float lifetime = 3f;

    private Vector3 direction;

    public void Initialize(Vector3 shootDirection, float arrowSpeed, int arrowDamage)
    {
        direction = shootDirection;
        speed = arrowSpeed;
        damage = arrowDamage;
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;

        lifetime -= Time.deltaTime;

        if (lifetime <= 0)
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}