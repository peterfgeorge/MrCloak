using System.Collections;
using MrCloak.Player;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpUI : MonoBehaviour
{
    public PowerUpUIType powerUpUIType;
    public Image emptyImage;
    public Image fullImage;

    private GameObject player;
    private bool usingPowerUp;
    public float cooldownTimer;
    public float cooldownAmount = 1.5f;
    private float percentageFilled;
    private float percentageDifference;
    private Coroutine cooldownRoutine;
    private RectTransform rt;
    private Vector3 originalScale;

    public enum PowerUpUIType
    {
        Roll,
        Blowhorn,
        Invisibility
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");

        if(emptyImage && fullImage)
        {
            emptyImage.type = Image.Type.Filled;
            fullImage.type = Image.Type.Filled;

            emptyImage.fillMethod = Image.FillMethod.Vertical;
            fullImage.fillMethod = Image.FillMethod.Vertical;

            emptyImage.fillOrigin = (int)Image.OriginVertical.Top;
            fullImage.fillOrigin = (int)Image.OriginVertical.Bottom;

            emptyImage.fillAmount = 0f;
            fullImage.fillAmount = 3f;
        }

        rt = GetComponent<RectTransform>();
        originalScale = rt.localScale;
    }

    public void EmptyImage()
    {
        fullImage.fillAmount = 0f;
        emptyImage.fillAmount = 1f;
        RectTransform rt = GetComponent<RectTransform>();
        rt.localScale *= 0.8f;
    }
    public void StartCooldownFillImage()
    {
        // If a cooldown is already running, stop it
        if (cooldownRoutine != null)
            StopCoroutine(cooldownRoutine);

        cooldownRoutine = StartCoroutine(CooldownFillImage());
    }

    private IEnumerator CooldownFillImage()
    {
        cooldownTimer = 0f;
        Vector3 startScale = rt.localScale;
        Vector3 endScale = originalScale;

        while (cooldownTimer < cooldownAmount)
        {
            cooldownTimer += Time.deltaTime;

            float t = cooldownTimer / cooldownAmount;

            float percentageFilled = t;
            float percentageDifference = 1f - percentageFilled;

            fullImage.fillAmount = percentageFilled;
            emptyImage.fillAmount = percentageDifference;

            rt.localScale = Vector3.Lerp(startScale, originalScale, percentageFilled);

            yield return null; // wait until next frame
        }

        // Ensure it ends filled completely
        fullImage.fillAmount = 1f;
        emptyImage.fillAmount = 0f;

        rt.localScale = endScale;

        // --- Bounce animation ---
        yield return StartCoroutine(Bounce(rt, endScale, 1.2f, 0.2f));
    }

    public IEnumerator Bounce(RectTransform rt, Vector3 originalScale, float bounceScale, float duration)
    {
        // Scale up
        float halfDuration = duration / 2f;
        float t = 0f;
        while (t < halfDuration)
        {
            t += Time.deltaTime;
            float progress = t / halfDuration;
            rt.localScale = Vector3.Lerp(originalScale, originalScale * bounceScale, progress);
            yield return null;
        }

        // Scale back down
        t = 0f;
        while (t < halfDuration)
        {
            t += Time.deltaTime;
            float progress = t / halfDuration;
            rt.localScale = Vector3.Lerp(originalScale * bounceScale, originalScale, progress);
            yield return null;
        }

        rt.localScale = originalScale; // make sure it ends exactly at normal scale
    }
}
