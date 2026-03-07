using UnityEngine;

public class GuardShooter : MonoBehaviour
{
    public GuardVision vision;
    public Transform firePoint;
    public GameObject bulletPrefab;

    public float bulletSpeed = 10f;
    public float fireRate = 2f;

    private float nextFireTime;

    void Awake()
    {
        if (vision == null)
            vision = GetComponent<GuardVision>();

        Debug.Log("GuardShooter attached: " + gameObject.name);
    }

    void Update()
    {
        if (vision == null) { Debug.Log("vision NULL"); return; }
        if (!vision.canSeePlayer) return;

        if (firePoint == null) { Debug.Log("firePoint NULL"); return; }
        if (bulletPrefab == null) { Debug.Log("bulletPrefab NULL"); return; }
        if (vision.player == null) { Debug.Log("vision.player NULL"); return; }

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + (1f / fireRate);
        }
    }

    void Shoot()
    {
        Vector2 dir = ((Vector2)vision.player.position - (Vector2)firePoint.position).normalized;

        GameObject b = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Rigidbody2D brb = b.GetComponent<Rigidbody2D>();
        if (brb != null)
            brb.linearVelocity = dir * bulletSpeed;

        // Rotate bullet to face direction (2D Z rotation)
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        b.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}