# 🌾 星露谷 AI 伴儿 · 小春（中文说明）

让 AI 在星露谷物语里陪你玩的 SMAPI 模组。

你玩你的，它玩它的，同一个农场同一天。它会自己种地、浇水、收菜、卖钱，会跑过来跟你说话，晚上写日记，第二天还记得昨天的事。分屏显示，你在左边，它在右边。

支持 Claude、GPT、Gemini，也支持任何 OpenAI 兼容的接口（包括本地模型）。

**这是一个基于上游项目的修改版。**

---

## 来源与署名

| | |
|---|---|
| 上游项目 | [duckxy166/stardew-ai-agent](https://github.com/duckxy166/stardew-ai-agent) |
| 上游许可 | MIT，Copyright (c) 2026 Duckxy |
| 我们的基线 | 上游提交 `b6919c80`（2026-10-26） |
| 我们改了什么 | 见 [CHANGES.md](CHANGES.md) |
| 本仓库改动部分 | 归 HAIPRO777，**禁止商用**（见 [LICENSE-CHANGES](LICENSE-CHANGES)） |

我们主要做了三件事：让 AI 能听见屏幕前的人类玩家说话，让 AI 能看见人类玩家在干什么，以及给 AI 加了一个自己改外貌的工具。细节全在 `CHANGES.md`。

完整的工具列表、配置项、HTTP 接口这些参考文档，上游写得很全，直接看上游的 `docs/` 目录。

---

## 装什么

五样东西：

1. **星露谷物语**（Steam 版，1.6 或更高）
2. **SMAPI 4.0+**，免费，让游戏能装模组
3. **.NET 6 运行时**，免费，SMAPI 需要它
4. **这个模组**，放进游戏的 `Mods` 文件夹
5. **一个 API Key**，AI 的"大脑钥匙"

不需要数据库，不需要 Python，不需要额外的东西。

---

## 装法

### 第一步，装 SMAPI

打开 [smapi.io](https://smapi.io)，下载安装器，双击运行。它会自动找到你的星露谷，点 Install。

如果提示缺 .NET，点它给的链接装 .NET 6，装完再点一次 Install。

### 第二步，放模组

把 `StardewMCP` 整个文件夹复制进游戏的 `Mods` 文件夹。

找不到游戏文件夹：Steam 库里右键星露谷 → 管理 → 浏览本地文件。

### 第三步，填 API Key

用记事本打开 `Mods/StardewMCP/config.json`，找到 `ApiKey` 那一行，把你的 key 填进引号里，保存。

引号要留着，key 前后不要有空格。

### 第四步，用 SMAPI 启动

不要从 Steam 直接点开始游戏，那样开的是原版，没有 AI。

双击 `StardewModdingAPI.exe`（游戏目录里那个）。

---

## 怎么跟它玩

- 进游戏后新建农场，画面会自动分成两半
- 按 **T** 打开聊天框跟它说话
- 游戏输入框不支持中文输入法，有两个办法：
  - 用拼音，比如 `ni zai gan ma`
  - 在别处打好中文复制，在聊天框里按 **Ctrl + V** 粘贴（推荐，更准）
- 想改它的样子，直接跟它说就行，它会自己照镜子改

---

## 编译

需要 Windows、星露谷 1.6+、SMAPI 4.0+、.NET 6 SDK。

```bash
cd mod/StardewMCP
dotnet build -c Release
```

---

## 许可

这个仓库里有两种许可，各管各的：

**上游部分（原版代码）—— MIT**，全文见 [LICENSE](LICENSE)。上游版权声明必须保留：

```
MIT License
Copyright (c) 2026 Duckxy
```

**我们改动和新增的部分 —— PolyForm Noncommercial 1.0.0**，全文见 [LICENSE-CHANGES](LICENSE-CHANGES)。一句话说清：

- 自己玩、学习、研究、改着玩、分享给别人 —— **免费，随便用**
- **拿去卖、拿去开店、拿去做产品收费 —— 不行，必须先找我授权**

商业授权联系：**3292513928@qq.com**

新增的人类对话功能、外貌工具、中文人设，都归这一条管。上游原版本来就能被人拿去商用，那部分我拦不住，也不归我管。
