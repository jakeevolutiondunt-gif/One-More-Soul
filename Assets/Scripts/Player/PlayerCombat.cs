using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour
{
    [Header("Balance")]
    [SerializeField] private int swordDamage = 12;
    [SerializeField] private float swordRange = 1f;
    [SerializeField] private float attackCooldown = 2f;

    [SerializeField] private int lungeDamage = 6;
    [SerializeField] private float lungeRange = 3f;
    [SerializeField] private float lungeCooldown = 2f;
    [SerializeField] private float arrowSpeed = 20f;

    [Header("Links")]
    [SerializeField] private GameObject swordObject;
    [SerializeField] private GameObject bowObject;
    [SerializeField] private GameObject arrowObject;
    [SerializeField] private GameObject arrowPrefab;

    private float nextLungeTime;

    private float nextAttackTime;

    private HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    private bool usingSword = true;

    private void Start()
    {
        swordObject.SetActive(true);
        bowObject.SetActive(false);
        arrowObject.SetActive(false);
    }



    private void Update()
    {
        if (Mouse.current != null &&
    Mouse.current.leftButton.wasPressedThisFrame &&
    Time.time >= nextAttackTime)
        {
            if (usingSword)
                Attack();
            else
                Shoot();

            nextAttackTime = Time.time + (usingSword ? attackCooldown : 1f);
        }

        if (usingSword &&
    Mouse.current != null &&
    Mouse.current.rightButton.wasPressedThisFrame &&
    Time.time >= nextLungeTime)
        {
            Lunge();
            nextLungeTime = Time.time + lungeCooldown;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            usingSword = true;
            swordObject.SetActive(true);
            bowObject.SetActive(false);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            usingSword = false;
            swordObject.SetActive(false);
            bowObject.SetActive(true);
        }
    }

    private void Attack()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position + transform.forward * swordRange,
            0.7f
        );

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();

            if (enemy != null)
                enemy.TakeDamage(swordDamage);
        }
    }
    private void Lunge()
    {
        Vector3 direction = transform.forward;
        float distance = lungeRange;

        hitEnemies.Clear();

        while (distance > 0)
        {
            float step = Mathf.Min(distance, 0.1f);

            GetComponent<CharacterController>().Move(direction * step);

            Collider[] hits = Physics.OverlapSphere(
                transform.position,
                0.7f
            );

            foreach (Collider hit in hits)
            {
                EnemyHealth enemy = hit.GetComponent<EnemyHealth>();

                if (enemy != null && hitEnemies.Add(enemy))
                    enemy.TakeDamage(lungeDamage);
            }

            distance -= step;
        }
    }

    private void Shoot()
    {
        Vector3 direction = transform.forward;

        GameObject arrow = Instantiate(
            arrowPrefab,
            arrowObject.transform.position,
            Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f)
        );

        ArrowProjectile projectile = arrow.GetComponent<ArrowProjectile>();
        projectile.Initialize(direction, arrowSpeed, 6);
    }
}