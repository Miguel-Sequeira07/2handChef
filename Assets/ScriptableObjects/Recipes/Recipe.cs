using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/Recipe", fileName = "NewRecipe")]
public class Recipe : ScriptableObject
{
    public string id;
    public string displayName;

    [Tooltip("Passos necessários para completar a receita")]
    public List<RecipeStep> steps;

    [Tooltip("Tolerância de tempo ± segundos para entregar com qualidade")]
    public float timingWindow = 2f;

    public QualityWeights qualityWeights;
}

public enum StepAction { Prep, Cook, Assemble, Serve }
public enum StationType { PrepStation, CookingStation, Oven, Assembler }

[System.Serializable]
public class RecipeStep
{
    public StepAction action;
    public StationType station;

    [Tooltip("Tempo mínimo antes de considerar 'no ponto'")]
    public float minTime;

    [Tooltip("Tempo ideal para qualidade máxima")]
    public float idealTime;

    [Tooltip("Após este tempo, passa para 'queimado'")]
    public float burnTime;

    public string[] requiredItems;
}

[System.Serializable]
public class QualityWeights
{
    public float timing = 0.6f;
    public float waste = 0.2f;
    public float accuracy = 0.2f;
}
