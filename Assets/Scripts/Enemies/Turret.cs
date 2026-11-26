using System.Collections;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform playerTargetPoint;
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private int damage = 2;

    PlayerHealth player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        StartCoroutine(ShootRoutine());
    }

    void Update()
    {
        turretHead.LookAt(playerTargetPoint);
    }

    IEnumerator ShootRoutine()
    {
        while (player != null)
        {
            yield return new WaitForSeconds(fireRate);
            Projectile projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity).GetComponent<Projectile>();
            projectile.transform.LookAt(playerTargetPoint);
            projectile.Init(damage);
        }
    }
}
