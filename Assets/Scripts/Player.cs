using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float detectionRange = 4f;
    public float shootInterval = 1f;
    public float rotationSpeed = 5f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public GameObject rangeIndicator;
    public Color[] colors;

    private SpriteRenderer sr;
    private float shootCountdown;
    private int colorIdx = 0;
    private Color activeColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        InitializeVisuals();
        shootCountdown = shootInterval;
    }

    void Update()
    {
        AimAtTarget();
        shootCountdown -= Time.deltaTime;
        if (shootCountdown <= 0f)
        {
            FireProjectile();
            shootCountdown = shootInterval;
        }
    }

    void OnMouseDown()
    {
        CyclePlayerColor();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            TriggerGameOver();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            TriggerGameOver();
        }
    }

    void InitializeVisuals()
    {
        CyclePlayerColor();
        if (rangeIndicator != null)
        {
            rangeIndicator.transform.localScale = Vector3.one * detectionRange * 2f;
            SpriteRenderer ri = rangeIndicator.GetComponent<SpriteRenderer>();
            if (ri != null)
            {
                Color tint = activeColor;
                tint.a = 0.12f;
                ri.color = tint;
            }
        }
    }

    void CyclePlayerColor()
    {
        if (colors == null || colors.Length == 0) return;
        colorIdx = (colorIdx + 1) % colors.Length;
        activeColor = colors[colorIdx];
        if (sr != null) sr.color = activeColor;
        if (rangeIndicator != null)
        {
            SpriteRenderer ri = rangeIndicator.GetComponent<SpriteRenderer>();
            if (ri != null)
            {
                Color tint = activeColor;
                tint.a = 0.12f;
                ri.color = tint;
            }
        }
    }

    void FireProjectile()
    {
        if (bulletPrefab == null || firePoint == null) return;
        GameObject b = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Bullet bs = b.GetComponent<Bullet>();
        if (bs != null) bs.SetBulletColor(activeColor);
    }

    void AimAtTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float best = Mathf.Infinity;
        foreach (GameObject e in enemies)
        {
            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < best && d <= detectionRange)
            {
                best = d;
                closest = e;
            }
        }
        if (closest != null)
        {
            Vector2 dir = (closest.transform.position - transform.position).normalized;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            Quaternion target = Quaternion.Euler(0f, 0f, ang);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }
    }

    void TriggerGameOver()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
