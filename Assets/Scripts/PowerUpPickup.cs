using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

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

    public Vector3 targetPos;      // set by PowerUpManager
    private Vector2 velocity;
    private bool homing = false;

    /// <summary>
    /// Called by PowerUpManager when the power-up is spawned.
    /// </summary>
    public void Initialize(Vector3 targetWorldPos)
    {
        // Debug.Log($"PowerUpPickup initialized with targetPos: {targetPos}");
        targetPos = targetWorldPos;

        // Reset scale
        Vector3 startPos = transform.position;
        transform.localScale = Vector3.zero;

        // Grow + rise animation
        Sequence s = DOTween.Sequence();
        s.Append(transform.DOMoveY(startPos.y + growUpwardOffset, growDuration).SetEase(Ease.OutQuad));
        s.Join(transform.DOScale(1f, growDuration).SetEase(Ease.OutBack));

        // Bob animation
        //s.Append(transform.DOMoveY(startPos.y, 0.1f)); // Snap back
        s.Append(transform.DOMoveY(startPos.y + bobDistance, bobDuration).SetLoops(bobLoops * 2, LoopType.Yoyo));

        // Start homing when finished
        s.OnComplete(() => homing = true);
    }

    public void Update()
    {
        if (!homing) return;

        // Homing motion
        Vector2 dir = ((Vector2)targetPos - (Vector2)transform.position).normalized;
        velocity += dir * homingAcceleration * Time.deltaTime;
        velocity = Vector2.ClampMagnitude(velocity, maxHomingSpeed);
        transform.position += (Vector3)(velocity * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPos) < collectDistance)
        {
            Collect();
        }
    }

    private void Collect()
    {
        homing = false;

        // Fade out + destroy
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.DOFade(0f, 0.2f).OnComplete(() =>
            {
                PowerUpManager.Instance.OnCollected(this);
                Destroy(gameObject);
                // Debug.Log("GameObject name: " + sr.gameObject.name);
            });
        }
        else
        {
            PowerUpManager.Instance.OnCollected(this);
            Destroy(gameObject);
            // Debug.Log("GameObject name: " + sr.gameObject.name);

        }
    }
}
