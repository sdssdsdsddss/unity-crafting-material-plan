using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Reusable.CraftingPlan
{
 /// <summary>材料需求项。</summary>
 public readonly struct Ingredient
 {
  /// <summary>稳定的物品唯一标识。</summary>
  public string ItemId {get;}
  /// <summary>数量。</summary>
  public long Count {get;}
  /// <summary>材料需求项。</summary>
  /// <param name="itemId">稳定非空物品 ID。</param>
  /// <param name="count">正数需求量。</param>
  public Ingredient(string itemId,long count)
  {
   if(string.IsNullOrWhiteSpace(itemId)||count<=0)throw new ArgumentException("Ingredient requires ID and positive count");
   ItemId=itemId;Count=count;
  }
 }
 /// <summary>物品需求及当前库存快照，不会修改库存。</summary>
 public readonly struct Requirement
 {
  /// <summary>稳定的物品唯一标识。</summary>
  public string ItemId {get;}
  /// <summary>需求总数量。</summary>
  public long Required {get;}
  /// <summary>快照中的库存数量。</summary>
  public long Available {get;}
  /// <summary>尚缺少的材料数量。</summary>
  public long Missing=>Math.Max(0,Required-Available);
  internal Requirement(string key,long required,long available){ItemId=key;Required=required;Available=available;}
 }
 /// <summary>聚合配方材料并计算可制作性。</summary>
 public sealed class MaterialPlan
 {
  private readonly ReadOnlyCollection<Ingredient> ingredients;
  /// <summary>按首次出现顺序聚合的只读材料列表。</summary>
  public IReadOnlyList<Ingredient> Ingredients=>ingredients;
  private MaterialPlan(List<Ingredient> list){ingredients=list.AsReadOnly();}
  /// <summary>建立指定批次的聚合需求；整数溢出时抛出异常。</summary>
  /// <param name="recipe">材料序列，可重复同一 ID。</param>
  /// <param name="batches">正批次数。</param>
  /// <returns>不可变需求计划。</returns>
  public static MaterialPlan Build(IEnumerable<Ingredient> recipe,long batches=1)
  {
   if(recipe==null)throw new ArgumentNullException(nameof(recipe));
   if(batches<=0)throw new ArgumentOutOfRangeException(nameof(batches));
   var counts=new Dictionary<string,long>(StringComparer.Ordinal);
   var order=new List<string>();
   foreach(var item in recipe)
   {
    if(string.IsNullOrWhiteSpace(item.ItemId)||item.Count<=0)throw new ArgumentException("Invalid default ingredient");
    if(!counts.TryGetValue(item.ItemId,out var previous))order.Add(item.ItemId);
    counts[item.ItemId]=checked(previous+checked(item.Count*batches));
   }
   var list=new List<Ingredient>(order.Count);
   foreach(var id in order)list.Add(new Ingredient(id,counts[id]));
   return new MaterialPlan(list);
  }
  /// <summary>计算每种材料的需求、库存和缺口。</summary>
  /// <param name="available">按 ID 返回非负库存数量。</param>
  /// <returns>只读 Requirement 列表。</returns>
  public IReadOnlyList<Requirement> Evaluate(Func<string,long> available)
  {
   if(available==null)throw new ArgumentNullException(nameof(available));
   var result=new List<Requirement>(ingredients.Count);
   foreach(var item in ingredients)
   {
    long have=available(item.ItemId);
    if(have<0)throw new InvalidOperationException("Inventory counts cannot be negative");
    result.Add(new Requirement(item.ItemId,item.Count,have));
   }
   return result.AsReadOnly();
  }
  /// <summary>检查当前快照是否足够满足需求。</summary>
  /// <param name="available">根据 ID 返回非负库存数量的查询函数。</param>
  /// <returns>所有需求满足为 true。</returns>
  public bool CanCraft(Func<string,long> available)
  {
   foreach(var requirement in Evaluate(available))if(requirement.Missing>0)return false;
   return true;
  }
  // Returns how many batches of the nonempty one-batch plan fit the snapshot.
  // An empty recipe is capped by the caller's maxBatches.
  /// <summary>计算当前计划能够重复执行多少次；空配方受上限限制。</summary>
  /// <param name="available">按 ID 查询非负库存。</param>
  /// <param name="maxBatches">可制作次数上限，非负。</param>
  /// <returns>可用库存允许的次数，不超过 maxBatches。</returns>
  public long MaxCraftable(Func<string,long> available,long maxBatches)
  {
   if(maxBatches<0)throw new ArgumentOutOfRangeException(nameof(maxBatches));
   foreach(var requirement in Evaluate(available))maxBatches=Math.Min(maxBatches,requirement.Available/requirement.Required);
   return maxBatches;
  }
 }
}
