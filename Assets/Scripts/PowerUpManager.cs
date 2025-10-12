using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using MrCloak.Saving;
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
    private PowerUpUI powerUpUI;
    private string powerUpUIName;
    private Image emptyImage;
    private Image fullImage;
    private RectTransform rt;
    private Vector3 originalScale;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        mainCam = GameObject.Find("Cinemachine Brain").GetComponent<Camera>();
        playerSprite = GameObject.Find("PlayerSprite");
        powerUpUI = GetComponent<PowerUpUI>();
        rt = GetComponent<RectTransform>();
        originalScale = rt.localScale;

        if (SaveData.Active.data.currentPowerUp != PowerUpType.None)
        {
            powerUpType = SaveData.Active.data.currentPowerUp;
            GameObject prefab = GetPrefab(powerUpType);
            powerUpUIName = prefab.name;
            OnCollected(null);
        }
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
        powerUpUIName = prefab.name;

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
        foreach (Transform child in powerUpUI.gameObject.transform) // clears current active sprites
        {
            child.gameObject.SetActive(false);
        }

        //Debug.Log("PowerUp collected: " + powerUp);
        string white = "White";
        string darkBlue = "DarkBlue";

        Transform whiteChild = null;
        Transform darkBlueChild = null;
        //Debug.Log("PowerUpUIName: " + powerUpUIName);

        if (powerUpType == PowerUpType.Blowhorn)
        {
            whiteChild = transform.Find("Blowhorn" + white);
            darkBlueChild = transform.Find("Blowhorn" + darkBlue);
        }
        else if (powerUpType == PowerUpType.Invisibility)
        {
            whiteChild = transform.Find("InvisibilityCloak" + white);
            darkBlueChild = transform.Find("InvisibilityCloak" + darkBlue);
            Debug.Log("Invisibility powerup collected");
        }
         // searches direct children only
        if (whiteChild != null)
        {
            whiteChild.gameObject.SetActive(true);
        }

        emptyImage = whiteChild.GetComponent<Image>();
        fullImage = darkBlueChild.GetComponent<Image>();

        SetPowerUpUIImages(emptyImage, fullImage);
        StartCoroutine(GetComponent<PowerUpUI>().Bounce(rt, originalScale, 1.2f, 0.2f));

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

    private void SetPowerUpUIImages(Image emptyImage, Image fullImage)
    {
        //Debug.Log("Setting PowerUp UI Images");
        powerUpUI.emptyImage = fullImage;
        powerUpUI.fullImage = emptyImage; // I know it's flipped but this is what works here
    }
}