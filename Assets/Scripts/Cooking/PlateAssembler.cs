using UnityEngine;
using System.Collections.Generic;

public class PlateAssembler : MonoBehaviour
{
    [Header("Plate Settings")]
    [Tooltip("Tags de ingredientes aceites na montagem.")]
    public string ingredientTag = "Ingredient";

    private List<CookableItem> itemsOnPlate = new();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(ingredientTag))
        {
            CookableItem item = other.GetComponent<CookableItem>();
            if (item && !itemsOnPlate.Contains(item))
            {
                itemsOnPlate.Add(item);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(ingredientTag))
        {
            CookableItem item = other.GetComponent<CookableItem>();
            if (item && itemsOnPlate.Contains(item))
            {
                itemsOnPlate.Remove(item);
            }
        }
    }

    /// <summary>
    /// Verifica se o prato montado corresponde à receita entregue.
    /// </summary>
    public bool ValidateRecipe(Recipe recipe)
    {
        // MVP: valida apenas pela quantidade de ingredientes necessários
        int required = recipe.steps.Count;

        if (itemsOnPlate.Count < required)
            return false;

        // opcional: verificar tipos específicos
        // neste MVP assume-se que a ordem dos passos = número de itens

        return true;
    }

    public void ClearPlate()
    {
        itemsOnPlate.Clear();
    }
}
