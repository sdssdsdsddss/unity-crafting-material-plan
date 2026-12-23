using Reusable.CraftingPlan;
using System;
static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
var recipe=new[]{new Ingredient("wood",3),new Ingredient("iron",1),new Ingredient("wood",4)};
var plan=MaterialPlan.Build(recipe);
Check(plan.Ingredients.Count==2&&plan.Ingredients[0].Count==7,"duplicates aggregate preserving order");
Check(!plan.CanCraft(k=>k=="wood"?6:1),"duplicate shortage");
Check(plan.CanCraft(k=>k=="wood"?7:1),"exact amount");
Check(plan.Evaluate(k=>k=="wood"?2:1)[0].Missing==5,"missing amount");
Check(MaterialPlan.Build(recipe,2).Ingredients[0].Count==14,"multi batch");
Check(plan.MaxCraftable(k=>k=="wood"?20:9,100)==2,"max craftable");
Check(MaterialPlan.Build(Array.Empty<Ingredient>()).MaxCraftable(k=>0,12)==12,"empty recipe bounded");
try{MaterialPlan.Build(new[]{new Ingredient("x",long.MaxValue)},2);throw new Exception("expected throw");}catch(OverflowException){Console.WriteLine("PASS overflow");}
try{MaterialPlan.Build(new Ingredient[1]);throw new Exception("expected throw");}catch(ArgumentException){Console.WriteLine("PASS default invalid");}
