using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ComfortOptions : MonoBehaviour
{
    [Header("XR References")]
    public XRRig xrRig;
    public ActionBasedContinuousMoveProvider smoothMove;
    public ActionBasedContinuousTurnProvider smoothTurn;
    public SnapTurnProviderBase snapTurn;

    [Header("Vignette Settings")]
    public Volume postProcessVolume;
    private Vignette vignette;

    [Header("Preferences")]
    public bool useSnapTurn = true;
    public bool useVignette = true;

    private const string PREF_SNAP = "COMFORT_SNAPTURN";
    private const string PREF_VIGN = "COMFORT_VIGNETTE";

    private void Awake()
    {
        LoadPreferences();
        ApplyComfortSettings();
    }

    private void Start()
    {
        if (postProcessVolume && postProcessVolume.profile.TryGet(out Vignette v))
        {
            vignette = v;
        }
    }

    // =========================
    // PUBLIC SETTINGS
    // =========================

    public void SetSnapTurn(bool active)
    {
        useSnapTurn = active;
        PlayerPrefs.SetInt(PREF_SNAP, active ? 1 : 0);
        ApplyComfortSettings();
    }

    public void SetVignette(bool active)
    {
        useVignette = active;
        PlayerPrefs.SetInt(PREF_VIGN, active ? 1 : 0);
        ApplyComfortSettings();
    }

    public void SetMovementSpeed(float speed)
    {
        if (smoothMove)
            smoothMove.moveSpeed = speed;
    }

    public void SetTurnSpeed(float speed)
    {
        if (smoothTurn)
            smoothTurn.turnSpeed = speed;
    }

    public void AdjustPlayerHeight(float offset)
    {
        if (xrRig != null)
        {
            xrRig.cameraYOffset = offset;
        }
    }

    // =========================
    // INTERNAL
    // =========================

    private void ApplyComfortSettings()
    {
        // Snap Turn
        if (snapTurn) snapTurn.enabled = useSnapTurn;
        if (smoothTurn) smoothTurn.enabled = !useSnapTurn;

        // Vignette
        if (vignette != null)
        {
            vignette.intensity.overrideState = useVignette;
            vignette.intensity.value = useVignette ? 0.45f : 0f;
        }
    }

    private void LoadPreferences()
    {
        useSnapTurn = PlayerPrefs.GetInt(PREF_SNAP, 1) == 1;
        useVignette = PlayerPrefs.GetInt(PREF_VIGN, 1) == 1;
    }
}
