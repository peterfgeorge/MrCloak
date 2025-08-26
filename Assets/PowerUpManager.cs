using UnityEngine;
using DG.Tweening;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;
    private GameObject playerSprite;
    private PowerUpType powerUpType;

    [Header("PowerUp Prefabs")]
    public GameObject blowhornPowerUpPrefab;
    public GameObject invisibilityPowerUpPrefab;

    [Header("UI Target")]
    public RectTransform uiTarget;   // where powerups should home toward in UI
    private Camera mainCam;

    public PowerUpPickup activePowerUp;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        mainCam = GameObject.Find("Cinemachine Brain").GetComponent<Camera>();
        playerSprite = GameObject.Find("PlayerSprite");
    }

    void Update()
    {
        if (activePowerUp != null)
        {
            Vector3 targetPos = GetUIWorldPos();
            activePowerUp.targetPos = targetPos;
        }
    }

    private Vector3 GetUIWorldPos()
    {
        if (uiTarget == null || mainCam == null)
            return Vector3.zero;

        Vector3 uiScreenPos = uiTarget.position;

        // Use the Z-plane your powerups exist on
        float zPlane = 0f;
        return mainCam.ScreenToWorldPoint(new Vector3(uiScreenPos.x, uiScreenPos.y, zPlane));
    }

    public void SpawnPowerUp(Vector3 position, PowerUpType type)
    {
        powerUpType = type;
        GameObject prefab = GetPrefab(type);
        if (prefab == null)
        {
            Debug.LogWarning("No prefab found for PowerUpType: " + type);
            return;
        }

        // If a powerup is already active, despawn it
        // if (activePowerUp != null)
        //     Destroy(activePowerUp.gameObject);

        GameObject obj = Instantiate(prefab, position, Quaternion.identity);
        PowerUpPickup pickup = obj.GetComponent<PowerUpPickup>();
        //Debug.Log("Is pickup null: " + (pickup == null));
        //Debug.Log("UI Target: " + uiTarget);
        if (pickup != null && uiTarget != null)
        {
            Vector3 uiScreenPos = uiTarget.position;
            float z = 0f;
            Vector3 targetWorldPos = mainCam.ScreenToWorldPoint(new Vector3(uiScreenPos.x, uiScreenPos.y, z));
            pickup.Initialize(targetWorldPos);
        }
    }

    private GameObject GetPrefab(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.Blowhorn: return blowhornPowerUpPrefab;
            case PowerUpType.Invisibility: return invisibilityPowerUpPrefab;
            default: return null;
        }
    }

    public void OnCollected(PowerUpPickup powerUp)
    {
        Debug.Log("PowerUp collected: " + powerUp);

        // Example: find child named "BlowhornWhite" and set it active
        Transform child = transform.Find("BlowhornWhite"); // searches direct children only
        if (child != null)
        {
            child.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Child 'BlowhornWhite' not found!");
        }

        // Clear active powerup reference
        if (activePowerUp == powerUp)
            activePowerUp = null;

        playerSprite.GetComponent<PlayerPowerUps>().powerUpType = powerUpType;
    }

    public void DespawnPowerUp()
    {
        if (activePowerUp != null)
        {
            Destroy(activePowerUp.gameObject);
            activePowerUp = null;
        }
    }
}