using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CostEffects : MonoBehaviour
{
    [SerializeField] private Volume globalVolume;

    [Header("Dizziness (per level)")]
    [SerializeField] private float distortionPerLevel = 0.15f;
    [SerializeField] private float aberrationPerLevel = 0.2f;

    [Header("Vision (per level)")]
    [SerializeField] private float vignettePerLevel = 0.15f;
    [SerializeField] private float maxVignette = 0.85f;
    [SerializeField] private float fogDensityPerLevel = 0.08f;
    [SerializeField] private float maxFogDensity = 0.45f; // keep a minimum sight distance for rule 7

    private void OnEnable()
    {
        CostManager.OnCostChanged += ApplyEffects;
    }

    private void OnDisable()
    {
        CostManager.OnCostChanged -= ApplyEffects;
    }

    private void Start()
    {
        ApplyEffects();
    }

    private void ApplyEffects()
    {
        if (CostManager.Instance == null)
        {
            Debug.Log("[CostEffects] No CostManager.Instance found yet.");
            return;
        }

        if (globalVolume == null || globalVolume.profile == null)
        {
            Debug.Log("[CostEffects] Global Volume or its profile is not assigned.");
            return;
        }

        int dizziness = CostManager.Instance.dizzinessCostLevel;
        int vision = CostManager.Instance.visionCostLevel;

        Debug.Log($"[CostEffects] Applying - dizziness={dizziness}, vision={vision}");

        // fetch fresh every call instead of caching in Awake,
        // so it always points at whatever profile is CURRENTLY assigned
        if (globalVolume.profile.TryGet(out LensDistortion lensDistortion))
        {
            lensDistortion.intensity.value = Mathf.Clamp(dizziness * distortionPerLevel, -1f, 1f);
            Debug.Log($"[CostEffects] Set LensDistortion to {lensDistortion.intensity.value}");
        }
        else
        {
            Debug.Log("[CostEffects] LensDistortion override not found on this profile.");
        }

        if (globalVolume.profile.TryGet(out ChromaticAberration chromaticAberration))
        {
            chromaticAberration.intensity.value = Mathf.Clamp01(dizziness * aberrationPerLevel);
            Debug.Log($"[CostEffects] Set ChromaticAberration to {chromaticAberration.intensity.value}");
        }
        else
        {
            Debug.Log("[CostEffects] ChromaticAberration override not found on this profile.");
        }

        if (globalVolume.profile.TryGet(out Vignette vignette))
        {
            vignette.intensity.value = Mathf.Min(vision * vignettePerLevel, maxVignette);
            Debug.Log($"[CostEffects] Set Vignette to {vignette.intensity.value}");
        }
        else
        {
            Debug.Log("[CostEffects] Vignette override not found on this profile.");
        }

        // real fog - actually limits sight distance down a corridor,
        // not just a cosmetic edge darkening
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared; // falls off harder at close range, better fit for tight corridors
        RenderSettings.fogDensity = Mathf.Min(vision * fogDensityPerLevel, maxFogDensity);
        Debug.Log($"[CostEffects] Set Fog Density to {RenderSettings.fogDensity}");
    }
}
