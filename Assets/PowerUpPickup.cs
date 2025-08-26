using UnityEngine;
using DG.Tweening;

public class PowerUpPickup : MonoBehaviour
{
    [Header("Animation Settings")]
    public float growDuration = 0.5f;
    public float growUpwardOffset = 0.5f;
    public float bobDistance = 0.2f;
    public float bobDuration = 0.5f;
    public int bobLoops = 2;

    [Header("Homing Settings")]
    public float homingAcceleration = 30f;
    public float maxHomingSpeed = 15f;
    public float collectDistance = 0.5f;

    private Vector3 targetPos;
    private Vector2 velocity;
    private bool homing = false;

    public void Initialize(Vector3 targetWorldPos)
    {
        targetPos = targetWorldPos;

        // Reset scale and position
        Vector3 startPos = transform.position;
        transform.localScale = Vector3.zero;

        // Grow + rise
        Sequence s = DOTween.Sequence();
        s.Append(transform.DOMoveY(startPos.y + growUpwardOffset, growDuration).SetEase(Ease.OutQuad));
        s.Join(transform.DOScale(1f, growDuration).SetEase(Ease.OutBack));

        // Bob
        s.Append(transform.DOMoveY(startPos.y, 0.1f)); // Snap to base Y
        s.Append(transform.DOMoveY(startPos.y + bobDistance, bobDuration).SetLoops(bobLoops * 2, LoopType.Yoyo));

        // Start homing after all tweens
        s.OnComplete(() => homing = true);
    }

    void Update()
    {
        if (!homing) return;

        // Homing motion
        Vector2 dir = ((Vector2)targetPos - (Vector2)transform.position).normalized;
        velocity += dir * homingAcceleration * Time.deltaTime;
        velocity = Vector2.ClampMagnitude(velocity, maxHomingSpeed);
        transform.position += (Vector3)(velocity * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPos) < collectDistance)
            Collect();
    }

    private void Collect()
    {
        homing = false;

        // Fade out and destroy
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.DOFade(0f, 0.2f).OnComplete(() => Destroy(gameObject));
        }
        else
        {
            Destroy(gameObject);
        }

        // ✅ You can trigger your power-up logic here too
        // e.g. PowerUpManager.Instance.OnCollected(this);
    }
}
