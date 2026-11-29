# 改动说明

本仓库是基于 [duckxy166/stardew-ai-agent](https://github.com/duckxy166/stardew-ai-agent) 的修改版。

- 上游：MIT 许可，版权归 Duckxy
- 基线提交：`b6919c80`（2026-10-26，"fix: smooth walking, reliable talk_to and finds seen on the way"）
- 本仓库改动部分：归 HAIPRO777

本文件只记录**我们相对上游改了什么**。上游原本的功能、文档、工具说明请看原仓库。

---

## 改了什么

### 1. 人类玩家说话，AI 能听见了

上游的 AI 只认得 AI 座位。人类玩家在聊天框打字，AI 收不到，所以它不会回应屏幕前的人。

新增 `mod/StardewMCP/Agent/HumanChat.cs`，用 Harmony 钩住游戏的聊天框，把人类玩家说的每句话送进每个 AI 座位的收件箱和事件流。

实现上有三个坑，都踩过了：

- 游戏里有**两个** `ChatBox.textBoxEnter` 重载，实际回车走的是 `textBoxEnter(string)`，不是 `textBoxEnter(TextBox)`。两个都钩上，用 IL 扫描确认过调用点。
- 同一句话会在两个重载里各触发一次，加了 0.5 秒去重。
- Harmony 前缀默认按**参数名**绑定，游戏改名就会崩。改成 `object[] __args` 按下标取参，不受参数名变化影响。

### 2. AI 能看见人类玩家在干什么

`Agent/Perception.cs` 的 `Others()` 原来只返回 `Role == Ai` 的座位，人类玩家被排除在外，AI 看不到屏幕前的人。

改成同时包含 `Role == Ai` 和 `Role == Human`。人类玩家的行为描述为 `a person at the keyboard, playing (no AI attached)`。

### 3. `say` 能对着人类玩家说了

`Agent/SocialTools.cs` 里 `OtherAis()` 改名为 `OtherPlayers()`，名单里加上人类座位。`say` 的 `heard` 名单、`Target()`、`Announce()` 全部改用这个名单。

### 4. AI 能自己改外貌（2026-11-28）

新增 `Agent/AppearanceTools.cs`，提供 `appearance` 工具：发型、发色、瞳色、肤色、鞋、配饰、性别，一次调用改多项。

- 不带参数调用时读取当前外貌，带参数时逐项修改
- 靠 `FunnyReflect.Call` 反射调用游戏 1.6 的 `Farmer.changeHairStyle` / `changeHairColor` / `changeEyeColor` / `changeSkinColor` / `changeShoeColor` / `changeAccessory` / `changePants` / `changeGender`
- `Agent/FunnyReflect.cs` 增加了带参数的 `Call` 重载：按参数类型做转换，可选参数自动补默认值，签名对不上就跳过而不是抛异常

已知限制：

- `pants` 参数在当前游戏版本上改不动（`changePants` 的单 int 签名对不上），其余参数正常
- 衬衫和裤子的**颜色**改不了，因为默认衣服的颜色是画进贴图的，不是运行时染色
- 外貌随存档保存。同一个存档里一直是她本人；新建农场会回到默认外貌

### 5. 默认人设与对话优先级（2026-11-28）

`assets/system_prompt.md` 里写了一套中文人设（名字、性格、说话风格），并加了两条最高优先级的规则：

- 主人在聊天框说话时，两秒内必须 `say` 回应，手头的活可以放下
- 主人在游戏里打不出中文，只能用拼音，AI 要按读音猜意思

> 这只是默认值。任何人都可以按自己的喜好改写这个文件，它只是一个 Markdown 文本。

---

## 文件清单

| 文件 | 类型 |
|---|---|
| `mod/StardewMCP/Agent/HumanChat.cs` | 新增 |
| `mod/StardewMCP/Agent/AppearanceTools.cs` | 新增 |
| `mod/StardewMCP/Agent/Perception.cs` | 修改 |
| `mod/StardewMCP/Agent/SocialTools.cs` | 修改 |
| `mod/StardewMCP/Agent/FunnyReflect.cs` | 修改 |
| `mod/StardewMCP/Agent/AgentTools.cs` | 修改 |
| `mod/StardewMCP/ModEntry.cs` | 修改 |
| `mod/StardewMCP/assets/system_prompt.md` | 修改 |

相对上游的改动量：

- 2026-11-22：4 个文件，+137 / −10
- 2026-11-28：4 个文件，+105 / −2，另有新增文件 `AppearanceTools.cs` 171 行

---

## 怎么编译

需要 Windows、星露谷 1.6+、SMAPI 4.0+、.NET 6 SDK。

```bash
cd mod/StardewMCP
dotnet build -c Release
```

编译时需要游戏的 DLL（由 SMAPI 的 ModBuildConfig 自动定位）。

想只做语法检查、不部署到 Mods 文件夹：

```bash
dotnet build -p:EnableModDeploy=false -p:EnableModZip=false
```

---

## 许可

这个仓库里有两种许可：

- **上游原版代码**：MIT，全文见 `LICENSE`。上游版权声明必须保留：

  ```
  MIT License
  Copyright (c) 2026 Duckxy
  ```

- **本仓库改动和新增的部分**：PolyForm Noncommercial 1.0.0，全文和文件清单见 `LICENSE-CHANGES`。个人使用、学习、修改、分享免费；**商业使用需要事先授权**（联系 3292513928@qq.com）。
