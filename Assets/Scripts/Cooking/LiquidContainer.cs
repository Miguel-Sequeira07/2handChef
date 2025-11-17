using UnityEngine;

public class LiquidContainer : MonoBehaviour
{
    [Header("Liquid Settings")]
    [Tooltip("Quantidade de líquido dentro do recipiente (0 a 1).")]
    [Range(0f, 1f)]
    public float fillAmount = 1f;

    [Tooltip("Ângulo mínimo para começar a verter.")]
    public float pourAngle = 45f;

    [Tooltip("Velocidade de drenagem (litros por segundo normalizados).")]
    public float pourSpeed = 0.5f;

    [Header("Visuals")]
    public Transform liquidSurface;       // para animar a superfície
    public ParticleSystem pourParticles;  // água/molho a cair

    private bool isPouring = false;

    void Update()
    {
        UpdateLiquidSurface();
        CheckPouring();
    }

    private void UpdateLiquidSurface()
    {
        if (liquidSurface == null) return;

        Vector3 localPos = liquidSurface.localPosition;
        localPos.y = -0.5f + fillAmount;
        liquidSurface.localPosition = localPos;
    }

    private void CheckPouring()
    {
        float angle = Vector3.Angle(transform.up, Vector3.up);

        if (angle > pourAngle && fillAmount > 0)
        {
            // Start pouring
            if (!isPouring)
            {
                isPouring = true;
                if (pourParticles) pourParticles.Play();
            }

            float drained = pourSpeed * Time.deltaTime;
            fillAmount = Mathf.Clamp01(fillAmount - drained);

        }
        else
        {
            // Stop pouring
            if (isPouring)
            {
                isPouring = false;
                if (pourParticles) pourParticles.Stop();
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!isPouring || fillAmount <= 0) return;

        // transfer to another container
        LiquidContainer otherContainer = other.GetComponent<LiquidContainer>();
        if (otherContainer)
        {
            float transfer = pourSpeed * Time.deltaTime;
            otherContainer.fillAmount = Mathf.Clamp01(otherContainer.fillAmount + transfer);
        }
    }
}
