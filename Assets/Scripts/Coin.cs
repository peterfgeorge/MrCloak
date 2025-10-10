using UnityEngine;
using DG.Tweening;

public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    public int value = 1;
    public CoinType coinType;

    [Header("Motion")]
    public float gravity = -9.8f;
    public float initialUpVelocity = 3f;
    public float bounceDampen = 0.5f;
    public float homingDelay = 0.5f;
    public float homingAcceleration = 30f;
    public float maxHomingSpeed = 15f;
    public float collectDistance = 0.5f;

    private Vector2 velocity;
    private bool homing;
    private float groundY;
    private SpriteRenderer sr;
    private bool isVerticalChest = false;
    private bool facingLeft = true;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Initialize(CoinSpawner spawner)
    {
        // Start tiny, scale up smoothly
        transform.localScale = Vector3.zero;
        transform.DOScale(1f, 0.3f);
        velocity = new Vector2(0, initialUpVelocity);
        
        // Record ground (spawner collider Y)
        groundY = spawner.GetGroundY();
        homing = false;
        sr.color = Color.white;
    }

    public void Initialize(CoinSpawner spawner, bool isVerticalChest, bool facingLeft)
    {
        this.isVerticalChest = isVerticalChest;
        this.facingLeft = facingLeft;
        {
            // Start tiny, scale up smoothly
            transform.localScale = Vector3.zero;
            transform.DOScale(1f, 0.3f);

            // Kick upward
            if (!isVerticalChest)
            {
                velocity = new Vector2(0, initialUpVelocity);
            }
            else
            {
                velocity = new Vector2(facingLeft ? -initialUpVelocity/4 : initialUpVelocity/4, initialUpVelocity);
            }

            // Record ground (spawner collider Y)
            groundY = spawner.GetGroundYVertical(transform.position.y);
            homing = false;
            sr.color = Color.white;
        }
    }

    public void ManagedUpdate(Vector3 uiWorldPos)
    {
        if (!homing)
        {
            // Simulate gravity
            velocity.y += gravity * Time.deltaTime;
            transform.position += (Vector3)(velocity * Time.deltaTime);

            // Bounce once
            if (transform.position.y <= groundY)
            {
                transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
                velocity.y = -velocity.y * bounceDampen;
                if (velocity.y < 0.1f) velocity.y = 0;

                // After 0.5s, start homing
                DOVirtual.DelayedCall(homingDelay, () => homing = true);
            }
        }
        else
        {
            Vector2 targetPos = uiWorldPos;

            // Compute direction toward the target
            Vector2 dir = (targetPos - (Vector2)transform.position).normalized;

            // Optional: scale acceleration by distance to reduce overshoot (tweakable)
            float distance = Vector2.Distance(transform.position, targetPos);
            Vector2 desiredVelocity = dir * maxHomingSpeed;

            // Smoothly adjust velocity toward desiredVelocity
            float homingStrength = 10f; // higher = more aggressive following
            velocity = Vector2.Lerp(velocity, desiredVelocity, homingStrength * Time.deltaTime);

            // Move
            transform.position += (Vector3)(velocity * Time.deltaTime);

            // Collect if close
            if (distance < collectDistance)
                Collect();

        }
    }

    private void Collect()
    {
        homing = false;

        sr.DOFade(0f, 0.2f).OnComplete(() =>
        {
            // 🔑 Increment coin counter here
            if (CoinUI.Instance != null)
                CoinUI.Instance.AddCoins(value);

            CoinManager.Instance.DespawnCoin(this);
        });
    }
}
