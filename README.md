# Crafting Material Plan / 合成配方材料计算

Aggregate crafting ingredients, calculate shortages and bound craftable batches without editing inventory.

聚合同类材料，计算缺口和可制作批次，不直接修改库存。

**Unity target:** 2022.3 LTS / Unity 6 · **C#** · **MIT**

## Quick start / 快速开始

1. In Unity, open Window → Package Manager → + → Install package from git URL. Paste:

   `https://github.com/sdssdsdsddss/unity-crafting-material-plan.git#v0.1.0`

   或下载 Release ZIP 后解压，选择 Add package from disk，选择根目录的 package.json。
2. Select the package → Samples → Import **Quick Start**. 选择包，导入 Quick Start 示例。
3. Attach to an empty GameObject and play; expected required 14, available 13, missing 1; max batches with 20 wood: 2.

挂空物体 Play；Console 应显示 required 14、available 13、missing 1，以及 20 木材最多 2 批。

完整示例脚本：

```csharp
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
```

[API 使用手册（中文）](Documentation~/API.zh-CN.md) · [版本记录](CHANGELOG.md) · [MIT License](LICENSE)

> Validation status: standalone C# core tests passed; Unity Editor, rendering and sample Play mode have not yet been run. 以下为预期效果，不是 Unity 实机验证结果。

避免同一材料在配方重复出现时高估可制作性，统一聚合需求、算材料缺口、多批制作上限，供 UI 和制作入口共用。不是完整制作框架，也不替调用者修改库存。
## 使用
解压到任意位置，在 Unity Package Manager → + → Add package from disk 选择 package.json。纯 C#，无 UnityEngine、ScriptableObject 或特定背包依赖。可将 ScriptableObject 配方转换为域模型。
    using Reusable.CraftingPlan;
    var ingredients = new [] { new Ingredient("wood", 3), new Ingredient("wood", 4) };
    var oneBatch = MaterialPlan.Build(ingredients);
    var max = oneBatch.MaxCraftable(id => 20, 99); // 2
    var plan = MaterialPlan.Build(ingredients, 2);
    var rows = plan.Evaluate(id => 13); // wood: 14 required, 1 missing
    bool ok = plan.CanCraft(id => 13); // false
调用者应在主线程或一致库存快照中取得数量，使用统一的真实物品 ID。MaxCraftable 表示当前 plan 的可执行次数（通常先 Build 原配方一次），免费配方采用明确上限。检查通过到扣除材料/添加产物之间的事务由背包系统负责，使用期间库存发生变化必须重新验证。不会自动消费或生成任何物品。
## 价值
[Unity-Crafting-System](https://github.com/ahmedAwedni/Unity-Crafting-System) 提供 SO 驱动的完整制作流程。本模块非常小、以数量计算和 UI 缺口数据为目标，无具体库存和物品依赖，适合嵌入现有系统；不声称功能唯一。
## 验证
独立 .NET 测试和 netstandard2.1 编译，附 Unity EditMode 测试未运行。。

已实际执行：独立 .NET 8 测试 9/9 通过，netstandard2.1 编译 0 错误、0 警告。Unity 引擎相关 Editor/组件未编译或实际运行。

## License

MIT. See [LICENSE](LICENSE).

## Run Unity EditMode tests / Unity 测试

在目标 Unity 工程的 Packages/manifest.json 的根级别加入或扩展 `"testables": ["com.sdasd.crafting-material-plan"]`，然后打开 Window → General → Test Runner，切换 EditMode 并运行对应测试。需要安装 Unity Test Framework。
