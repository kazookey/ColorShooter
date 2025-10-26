using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    private SpriteRenderer sr;
    private Color col;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && col != default(Color)) sr.color = col;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    public void SetBulletColor(Color c)
    {
        col = c;
        if (sr != null) sr.color = c;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy en = other.GetComponent<Enemy>();
            if (en != null && ColorsApproximatelyEqual(en.ProvideColor(), col))
            {
                if (GameManager.Instance != null) GameManager.Instance.AddScore(1);
                Destroy(other.gameObject);
                Destroy(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    bool ColorsApproximatelyEqual(Color a, Color b)
    {
        return Mathf.Approximately(a.r, b.r) && Mathf.Approximately(a.g, b.g) && Mathf.Approximately(a.b, b.b);
    }
}
