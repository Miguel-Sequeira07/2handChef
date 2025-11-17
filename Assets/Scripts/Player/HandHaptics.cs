using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class HandHaptics : MonoBehaviour
{
    [Header("Controller")]
    public XRBaseController controller;

    [Header("Default Haptics")]
    [Tooltip("Intensidade padrão (0 a 1)")]
    [Range(0f, 1f)]
    public float defaultAmplitude = 0.4f;

    [Tooltip("Duração padrão da vibração")]
    public float defaultDuration = 0.1f;

    private void Reset()
    {
        controller = GetComponent<XRBaseController>();
    }

    /// <summary>
    /// Trigger básico de vibração (para agarrar, clicar, etc.)
    /// </summary>
    public void Pulse()
    {
        if (controller != null)
            controller.SendHapticImpulse(defaultAmplitude, defaultDuration);
    }

    /// <summary>
    /// Vibração personalizada com intensidades e durações diferentes.
    /// </summary>
    public void Pulse(float amplitude, float duration)
    {
        if (controller != null)
            controller.SendHapticImpulse(amplitude, duration);
    }

    /// <summary>
    /// Vibração contínua (ideal para cortar ou frição)
    /// </summary>
    public void ContinuousPulse(float amplitude)
    {
        if (controller != null)
            controller.SendHapticImpulse(amplitude, Time.deltaTime);
    }

    /// <summary>
    /// Chamar isto quando estiver a cortar ingredientes
    /// (o ritmo dos cortes pode aumentar amplitude)
    /// </summary>
    public void PulseCutFeedback()
    {
        float amplitude = Random.Range(0.2f, 0.6f);
        Pulse(amplitude, 0.05f);
    }
}
