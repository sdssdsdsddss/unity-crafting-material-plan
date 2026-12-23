using NUnit.Framework;
namespace Reusable.CraftingPlan.Tests
{
 public class CraftingPlanTests
 {
 [Test] public void DuplicateRequirements(){var p=MaterialPlan.Build(new[]{new Ingredient("wood",2),new Ingredient("wood",4)});Assert.IsFalse(p.CanCraft(_=>5));Assert.AreEqual(1,p.Evaluate(_=>5)[0].Missing);}
 [Test] public void BatchLimit(){var p=MaterialPlan.Build(new[]{new Ingredient("wood",3)});Assert.AreEqual(2,p.MaxCraftable(_=>8,10));}
 }
}
