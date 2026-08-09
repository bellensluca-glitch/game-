using UnityEngine;

/// <summary>
/// Simple hit feedback: screen flash and optional camera shake.
/// Hook PlayHit() when the player is hit or when hits land.
/// Requires a UI Canvas overlay for flash if used (not mandatory).
/// </summary>
public class HitFeedback : MonoBehaviour
{
    public CanvasGroup flashCanvas; // semi-transparent white image covering screen
    public float flashAmount = 0.6f;
    public float flashFadeSpeed = 4f;
    public Transform cameraTransform;
    public float shakeAmount = 0.15f;
    public float shakeDuration = 0.15f;

    private float flashAlpha = 0f;
    private float shakeTimer = 0f;
    private Vector3 shakeOrig;

    void Start()
    {
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        if (cameraTransform != null) shakeOrig = cameraTransform.localPosition;
    }

    void Update()
    {
        if (flashCanvas != null)
        {
            flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, Time.deltaTime * flashFadeSpeed);
            flashCanvas.alpha = flashAlpha;
        }

        if (shakeTimer > 0f && cameraTransform != null)
        {
            cameraTransform.localPosition = shakeOrig + Random.insideUnitSphere * shakeAmount * (shakeTimer / shakeDuration);
            shakeTimer -= Time.deltaTime;
            if (shakeTimer <= 0f) cameraTransform.localPosition = shakeOrig;
        }
    }

    public void PlayHit(float intensity = 1f)
    {
        flashAlpha = flashAmount * intensity;
        shakeTimer = shakeDuration * intensity;
    }
}
