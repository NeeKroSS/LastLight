using UnityEngine;

public class Spark : MonoBehaviour
{
    private static Sprite sparkSprite;

    private Vector2 velocity;
    private float life;
    private float maxLife;
    private SpriteRenderer spriteRenderer;

    public static void Burst(Vector3 position, int count, Color? color = null)
    {
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Spark");
            go.transform.position = position;
            var spark = go.AddComponent<Spark>();
            spark.Init(color ?? Color.Lerp(new Color(1f, 0.85f, 0.4f), new Color(0.45f, 0.95f, 1f), Random.value));
        }
    }

    private void Init(Color color)
    {
        if (sparkSprite == null)
        {
            var texture = new Texture2D(2, 2) { filterMode = FilterMode.Point };
            texture.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            texture.Apply();
            sparkSprite = Sprite.Create(texture, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 32f);
        }

        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sparkSprite;
        spriteRenderer.color = color;
        spriteRenderer.sortingOrder = 20;
        transform.localScale = Vector3.one * Random.Range(1f, 2.2f);

        velocity = Random.insideUnitCircle.normalized * Random.Range(2f, 6f) + Vector2.up * 2f;
        maxLife = life = Random.Range(0.35f, 0.8f);
    }

    private void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        velocity += Vector2.down * 12f * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        Color c = spriteRenderer.color;
        c.a = life / maxLife;
        spriteRenderer.color = c;
    }
}
