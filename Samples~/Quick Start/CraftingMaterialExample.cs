using UnityEngine;
using Reusable.CraftingPlan;
public class CraftingMaterialExample : MonoBehaviour
{
    void Start()
    {
        var recipe = new[]{new Ingredient("wood",3), new Ingredient("wood",4)};
        var plan = MaterialPlan.Build(recipe,2);
        foreach (var row in plan.Evaluate(id=>13))
            Debug.Log($"{row.ItemId}: required {row.Required}, available {row.Available}, missing {row.Missing}");
        Debug.Log($"Max batches with 20 wood: {MaterialPlan.Build(recipe).MaxCraftable(id=>20,99)}");
    }
}
