using UnityEngine;

public enum CookState { Raw, Perfect, Burnt }

public class CookableItem : MonoBehaviour
{
    [Header("Cooking State")]
    public CookState state = CookState.Raw;

    [Tooltip("0 = cru, 1 = queimado")]
    public float cookProgress = 0f;

    [Tooltip("Velocidade de cozedura multiplicada pela estação")]
    public float heatMultiplier = 1f;

    [Header("Visual Feedback")]
    public Renderer targetRenderer;
    public Material rawMat;
    public Material perfectMat;
    public Material burntMat;

    private void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponentInChildren<Renderer>();
    }

    public void ApplyHeat(float dt)
    {
        cookProgress += dt * heatMultiplier;

        if (cookProgress < 0.6f)
            state = CookState.Raw;
        else if (cookProgress < 1.0f)
            state = CookState.Perfect;
        else
            state = CookState.Burnt;

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (targetRenderer == null) return;

        switch (state)
        {
            case CookState.Raw:
                if (rawMat) targetRenderer.material = rawMat;
                break;

            case CookState.Perfect:
                if (perfectMat) targetRenderer.material = perfectMat;
                break;

            case CookState.Burnt:
                if (burntMat) targetRenderer.material = burntMat;
                break;
        }
    }
}
