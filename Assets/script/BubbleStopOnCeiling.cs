using System.Collections.Generic;
using UnityEngine;

public class BubbleStopOnCeiling : MonoBehaviour
{
    private Rigidbody2D rb;
    public ShooterController shooter;

    [SerializeField] private float gridSize = 0.45f;
    [SerializeField] private float topLimitY = 5.2f;
    [SerializeField] private float searchRadius = 1.0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ceiling") && !collision.gameObject.CompareTag("Bubble"))
            return;

        // dừng bóng
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        // snap vị trí
        Vector3 pos = transform.position;
        float snappedX = Mathf.Round(pos.x / gridSize) * gridSize;
        float snappedY = Mathf.Round(pos.y / gridSize) * gridSize;

        if (snappedY > topLimitY)
            snappedY = topLimitY;

        transform.position = new Vector3(snappedX, snappedY, 0f);

        // kiểm tra nổ
        CheckMatchAndPop();

        if (shooter != null)
        {
            shooter.AllowShootAgain();
        }
    }

    void CheckMatchAndPop()
    {
        BubbleColor myColor = GetComponent<BubbleColor>();
        if (myColor == null) return;

        List<GameObject> cluster = FindConnectedSameColor(gameObject, myColor.colorId);

        if (cluster.Count >= 3)
        {
            foreach (GameObject bubble in cluster)
            {
                if (bubble != null)
                    Destroy(bubble);
            }
        }
    }

    List<GameObject> FindConnectedSameColor(GameObject startBubble, string targetColor)
    {
        List<GameObject> result = new List<GameObject>();
        Queue<GameObject> queue = new Queue<GameObject>();
        HashSet<GameObject> visited = new HashSet<GameObject>();

        queue.Enqueue(startBubble);
        visited.Add(startBubble);

        while (queue.Count > 0)
        {
            GameObject current = queue.Dequeue();
            result.Add(current);

            Collider2D[] hits = Physics2D.OverlapCircleAll(current.transform.position, searchRadius);

            foreach (Collider2D hit in hits)
            {
                if (!hit.CompareTag("Bubble")) continue;

                GameObject other = hit.gameObject;
                if (other == current) continue;
                if (visited.Contains(other)) continue;

                BubbleColor otherColor = other.GetComponent<BubbleColor>();
                if (otherColor == null) continue;
                if (otherColor.colorId != targetColor) continue;

                visited.Add(other);
                queue.Enqueue(other);
            }
        }

        return result;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("LoseLine"))
        {
            Debug.Log("GAME OVER");
            Time.timeScale = 0f;
        }
    }
}