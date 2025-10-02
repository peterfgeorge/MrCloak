using UnityEngine;
using System.Collections;

public class CoinStack : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private CoinSpawner coinSpawner;
    private Collider2D col;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        coinSpawner = GetComponent<CoinSpawner>();
        col = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            col.enabled = false;
            coinSpawner.SpawnWave();
            StartCoroutine(FadeOutSprite());
            StartCoroutine(DestroyAfterDelay());
        }
    }

    private IEnumerator FadeOutSprite()
    {
        float duration = 2f;
        float elapsed = 0f;
        Color originalColor = spriteRenderer.color;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }
        spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
    }
  
    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }
}
