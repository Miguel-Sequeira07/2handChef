using UnityEngine;

public enum IngredientPrepState { Whole, Cut, Chopped }

public class IngredientState : MonoBehaviour
{
    [Header("Preparation Settings")]
    public IngredientPrepState prepState = IngredientPrepState.Whole;

    [Tooltip("Golpes necessários para mudar para 'Cut'")]
    public int cutsToSlice = 3;

    [Tooltip("Golpes necessários após cortar para virar 'Chopped'")]
    public int cutsToChop = 6;

    private int cutCount = 0;

    [Header("Visual Feedback")]
    public GameObject wholeModel;
    public GameObject cutModel;
    public GameObject choppedModel;

    void Start()
    {
        UpdateVisuals();
    }

    public void ApplyCut()
    {
        cutCount++;

        if (cutCount >= cutsToChop)
        {
            prepState = IngredientPrepState.Chopped;
        }
        else if (cutCount >= cutsToSlice)
        {
            prepState = IngredientPrepState.Cut;
        }

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (wholeModel) wholeModel.SetActive(prepState == IngredientPrepState.Whole);
        if (cutModel) cutModel.SetActive(prepState == IngredientPrepState.Cut);
        if (choppedModel) choppedModel.SetActive(prepState == IngredientPrepState.Chopped);
    }
}
