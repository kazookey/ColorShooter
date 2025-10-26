using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Color[] colors;
    public float speed = 2f;

    private SpriteRenderer sr;
    private Color enemyColor;
    private Transform playerTransform;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        LocatePlayerReference();
        AssignRandomColor();
    }

    void Update()
    {
        if (playerTransform != null) AdvanceTowardsPlayer();
    }

    void LocatePlayerReference()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTransform = p.transform;
        else
        {
            Player pl = FindObjectOfType<Player>();
            if (pl != null) playerTransform = pl.transform;
        }
    }

    void AssignRandomColor()
    {
        if (colors != null && colors.Length > 0) enemyColor = colors[Random.Range(0, colors.Length)];
        else enemyColor = Color.gray;
        if (sr != null) sr.color = enemyColor;
    }

    void AdvanceTowardsPlayer()
    {
        Vector2 pos = transform.position;
        Vector2 target = playerTransform.position;
        Vector2 next = Vector2.MoveTowards(pos, target, speed * Time.deltaTime);
        transform.position = new Vector3(next.x, next.y, transform.position.z);
    }

    public Color ProvideColor()
    {
        return enemyColor;
    }
}
