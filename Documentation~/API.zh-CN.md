# 合成配方材料计算 · API 使用手册

聚合同类材料，计算缺口和可制作批次，不直接修改库存。
## 公共接口

### `Runtime/MaterialPlan.cs`

`public readonly struct Ingredient`

材料需求项。


`public string ItemId`

稳定的物品唯一标识。


`public long Count`

数量。


`public Ingredient(string itemId,long count)`

材料需求项。

- `itemId`：稳定非空物品 ID。
- `count`：正数需求量。

`public readonly struct Requirement`

物品需求及当前库存快照，不会修改库存。


`public string ItemId`

稳定的物品唯一标识。


`public long Required`

需求总数量。


`public long Available`

快照中的库存数量。


`public long Missing`

尚缺少的材料数量。


`public sealed class MaterialPlan`

聚合配方材料并计算可制作性。


`public IReadOnlyList<Ingredient> Ingredients`

按首次出现顺序聚合的只读材料列表。


`public static MaterialPlan Build(IEnumerable<Ingredient> recipe,long batches=1)`

建立指定批次的聚合需求；整数溢出时抛出异常。

- `recipe`：材料序列，可重复同一 ID。
- `batches`：正批次数。
- 返回：不可变需求计划。

`public IReadOnlyList<Requirement> Evaluate(Func<string,long> available)`

计算每种材料的需求、库存和缺口。

- `available`：按 ID 返回非负库存数量。
- 返回：只读 Requirement 列表。

`public bool CanCraft(Func<string,long> available)`

检查当前快照是否足够满足需求。

- `available`：根据 ID 返回非负库存数量的查询函数。
- 返回：所有需求满足为 true。

`public long MaxCraftable(Func<string,long> available,long maxBatches)`

计算当前计划能够重复执行多少次；空配方受上限限制。

- `available`：按 ID 查询非负库存。
- `maxBatches`：可制作次数上限，非负。
- 返回：可用库存允许的次数，不超过 maxBatches。

## 快速集成与预期结果
挂空物体 Play；Console 应显示 required 14、available 13、missing 1，以及 20 木材最多 2 批。
## 生命周期与限制
详见主 README 的使用契约、参数单位及验证说明。所有示例预期值尚未在 Unity Editor 实机运行。
