# 太吾绘卷纪念版「蛐蛐透视」Mod 实施计划

> 已按你的要求确定：**有蛐蛐时只显示名称，不显示任何品阶文字；品阶完全由字体颜色表达**。
> 目标仓库：https://github.com/xiangwenbin1994/Taiwu-CricketReveal.git
> 2026-12-09 实机修订：游戏内部品质 `1=九品、9=一品`，显示品阶 = `10 - 内部品质`。因此「真乌」内部 8 → 二品橙色。源码已按此修正，并为 Ctrl+F9 增加 2 秒屏幕提示。
> 2026-12-09 颜色最终修订：不再自行映射颜色，直接调用游戏 `DateFile.SetColoer(20001 + 内部品质)`，与物品品阶颜色（六品淡蓝、二品橙等）完全一致；九品保留半透明灰色。
> 2026-12-09 品阶最终修订：以 `max(颜色等级, 部位等级)` 为准（与游戏 `GetItemDate(itemId,8)` 一致）；`cricketDate[3]` 只是抓取判定用的平均值，不用于颜色。正黑宝石头：颜色 2 / 部位 4 → 4 → 六品 `#8FBAE7` 淡蓝；真乌 8 → 二品橙。

## 目标与验收

在「抓蛐蛐」界面显示每个草丛/石缝内隐藏蛐蛐的**名称**，文字颜色按品阶：

| 品阶 | 颜色 |
|---|---|
| 九品 | 透明灰 |
| 八品 | 白色 |
| 七品 | 青草绿 |
| 六品 | 淡蓝色 |
| 五品 | 深蓝色 |
| 四品 | 紫色 |
| 三品 | 金色 |
| 二品 | 橙色 |
| 一品 | 红色 |

验收：

- UMM 正常加载 `CricketReveal.dll`，无补丁失败。
- 每个有蛐蛐的格子只显示名称（如「青大头」），颜色符合上表；不显示「三品」等文字。
- 空位显示「无」或按配置隐藏；文字不挡点击，关闭界面后消失。
- 不修改游戏数据、不赠送蛐蛐、不改存档、不改游戏本体文件。
- 源码可离线构建，产物安装到 `Mods\CricketReveal\`。
- 本地 git 已提交并推送到目标仓库；若沙箱网络仍被阻断，交付本机可执行的 `push.ps1`。

## 已确认的游戏机制

- 抓蛐蛐界面为 `GetQuquWindow`；公开字段 `Dictionary<int,int[]> cricketDate`、`Image[] placeImage`。
- `cricketDate[i]`：`[0]` 地点，`[1]` 颜色 ID，`[2]` 部位 ID（0 = 无部位/蛐蛐王），`[3]` 平均等级，`[4..8]` 鸣叫相关。
- **品阶 = max(颜色等级, 部位等级)**，与游戏 `DateFile.GetItemDate(itemId, 8)` 一致；不是 `[3]`。该值是游戏**内部品质**（1=九品、9=一品），显示品阶 = `10 - 内部品质`。
- 名称按游戏 `GetItemDate(itemId, 0)` 规则拼接：
  - 部位为 0：取颜色名；
  - 否则比较颜色/部位优先级 `[2]`，按「部位名+颜色名后缀」或「颜色名前缀+部位名」拼接。
- `DateFile.cricketDate`、`DateFile.font` 公开可用。
- 每次打开界面都会执行 `GetQuquWindow.SetGetQuquWindow()` 生成数据。
- UMM 0.12.2 支持**无参** `Load()`，因此 Mod 不依赖 UMM 注入类型。
- 已用 `CheatModFix\recovery\Assembly-CSharp.decrypted.dll` 与当前运行程序集逐项对比，`GetQuquWindow` 签名一致。

## 实现

### 目录

在 `Mods\CricketReveal\` 建立 Mod + git 仓库根：

```text
Info.json
config.txt
CricketReveal.dll        # 构建产物，提交到仓库
README.md / LICENSE
build.ps1 / push.ps1
.gitignore
src/{Main,Config,CricketData,Labels,Patches,ToggleBehaviour}.cs
tests/{CricketDataTests.cs,test.ps1}
ref/                     # 解密参考程序集，gitignore
dist/                    # 可选发布 zip，gitignore
```

### 入口与补丁

`Main.Load()`（无参）：

- 读 `config.txt`；`HarmonyInstance.Create("CricketReveal").PatchAll(...)`。
- 创建 `DontDestroyOnLoad` 的 `ToggleBehaviour`（Ctrl+F9 开关）。
- 异常捕获并写 `CricketReveal.log` + `Debug.Log`；失败返回 false。

补丁：

```csharp
[HarmonyPatch(typeof(GetQuquWindow), "SetGetQuquWindow")] [HarmonyPostfix]
static void Postfix(GetQuquWindow __instance) => Labels.Show(__instance);

[HarmonyPatch(typeof(GetQuquWindow), "CloseGetQuquWindow")] [HarmonyPrefix]
static void Prefix() => Labels.HideAll();

[HarmonyPatch(typeof(GetQuquWindow), "OnDisable")] [HarmonyPostfix]
static void PostfixDisable() => Labels.HideAll();
```

不补丁点击/抓取逻辑，不改变游戏行为。

### 显示

- 为每个 `placeImage[i]` 建子 `UnityEngine.UI.Text`（`raycastTarget=false`），字体优先 `DateFile.instance.font`，退回界面自带字体，再退回内置字体。
- `fontSize` 默认 28（可配），居中锚点，`Outline` 黑色描边，`SetAsLastSibling` 置顶。
- **有蛐蛐：`text = 名称`**；`color = 品阶颜色`。
- 空位：`text = "无"`，灰色半透明；`showEmpty=false` 时隐藏。
- `Labels.Show` 在每次界面打开后重建/刷新；`HideAll` 在关闭/禁用/开关关闭时隐藏。

### 名称/品阶/颜色

`CricketData.cs` 提供纯函数（参数为 `Dictionary<int, Dictionary<int,string>>`）：

- `GetName`：复刻游戏规则，缺失键/无 `|`/解析失败容错。
- `GetGrade`：max(颜色等级, 部位等级)；部位为 0 只取颜色；无效回退 `[3]` 再回退 9。
- `GetGradeColor`：
  - 1 `#FF0000` 红；2 `#FF8C00` 橙；3 `#FFD700` 金；4 `#A020F0` 紫；5 `#1E3CDC` 深蓝；6 `#66CCFF` 淡蓝；7 `#66CC44` 青草绿；8 `#FFFFFF` 白；9 `#A0A0A0` alpha ≈0.55 透明灰；空位 `#808080` alpha ≈0.35。
- `GetGradeName` 仅用于 `debug=true` 日志，不进入 UI。

### 配置

```ini
enabled=true
showEmpty=true
fontSize=28
offsetY=10
debug=false
```

缺文件自动写默认；数值钳制；Ctrl+F9 运行时开关（不持久化）。

### 构建与安装

`build.ps1`：

1. 游戏根目录默认 `$PSScriptRoot\..\..`。
2. 参考程序集优先 `CheatModFix\recovery\Assembly-CSharp.decrypted.dll`，否则用安装器的 `Xxtea.XXTEA` 解密当前 `Managed\Assembly-CSharp.dll` 到 `ref\`；用 dnlib 校验 `GetQuquWindow`/`cricketDate`/`placeImage`/`DateFile.cricketDate`/`DateFile.font`。
3. 用系统 `csc.exe` 编译，`/codepage:65001`，引用 `Assembly-CSharp.decrypted.dll`、`0Harmony12.dll`、`UnityEngine.CoreModule/UI/UIModule/TextRenderingModule/InputModule/UnityEngine.dll`。
4. dnlib 校验产物：`CricketReveal.Main.Load` 无参静态、三个补丁目标存在、程序集引用正确。
5. 备份并更新 `Mods\UnityModManager.xml`，追加 `<Mod Id="CricketReveal" Enabled="true" />`。
6. 可选生成 `dist\Taiwu-CricketReveal-1.0.0.zip`。

不修改 `Assembly-CSharp.dll`、`UnityPlayer.dll`、存档等游戏本体文件。

### 验证

- 编译 + dnlib 静态校验。
- `tests\test.ps1` 用合成数据测：名称拼接、部位为 0、品阶取最大、九品/一品颜色、缺失键容错。
- 启动游戏查 `Mods\UnityModManager.log` 是否有加载错误；若我无法自动进入抓蛐蛐事件，会提供 `debug=true` 日志和检查清单，请你在游戏内触发一次并反馈，我据此调字号/偏移。
- 游戏更新导致补丁失效时，Mod 只记录错误并加载失败，不影响游戏启动。

## GitHub

- 仓库：`https://github.com/xiangwenbin1994/Taiwu-CricketReveal.git`（已确认空仓库、公开、默认分支 `master`）
- Mod：Id `CricketReveal`，显示名 `蛐蛐透视`，作者 `BigFatFish`。
- 本地：`git init -b master`；`user.name=BigFatFish`；`user.email=xiangwenbin1994@users.noreply.github.com`；remote 指向上述地址；提交 `feat: 蛐蛐透视 v1.0.0 — 抓蛐蛐界面显示隐藏蛐蛐`。
- 提交内容包含源码、`Info.json`、`config.txt`、构建脚本、README、LICENSE、`CricketReveal.dll`；`ref/`、`dist/`、日志、pdb 忽略。
- 当前沙箱直连 GitHub 被阻断；优先尝试直接 push（需批准 `danger-full-access`），失败则交付 `push.ps1`：
  - 默认用户名 `xiangwenbin1994`；
  - 用 `Read-Host -AsSecureString` 读 PAT；
  - 仅进程内用 `http.extraheader` 推送 `master`；
  - 不写入仓库/`.git/config`/`~/.git-credentials`；用完请撤销 PAT。
- **需要你提供**：细粒度 PAT（仅 `Taiwu-CricketReveal`，`Contents: Read and write`）或 classic `repo` PAT；并确认 commit 邮箱。若你想让我在沙箱内直接推，请批准 `danger-full-access`，但网络仍可能不通。

## 边界与假设

- 空/缺失数据跳过；名称缺失显示 `???`；品阶无效回退 9（只影响颜色）。
- 字体为空则回退并警告；文字被裁剪时用 `fontSize`/`offsetY` 调整，仍不行则改为 `getQuquWindow` 根节点覆盖层。
- 其他 Mod 修改 `cricketDate`：Postfix 读取最终数据，之后的变化可能导致短暂不一致，日志可排查。
- 假设游戏保持当前纪念版 build 15087254，UMM 0.12.2 已安装启用，构建/安装时游戏关闭。
- 接受 Ctrl+F9 开关和 `config.txt` 配置方式。

## 实施顺序

1. 写入 `PLAN.md`（当前工作区根目录，并复制到仓库根）。
2. 创建目录与源码/配置/构建/推送/文档。
3. 实现 `CricketData`、`Config`、`Labels`、`Patches`、`Main`、`ToggleBehaviour`。
4. `build.ps1` 构建 + dnlib 静态校验；`tests\test.ps1` 单测。
5. 更新 UMM XML；启动游戏冒烟测试；必要时按日志调整布局。
6. `git init`/提交/配置 remote；按你提供的 PAT 推送，或交付 `push.ps1` 本机执行。
7. 生成发布 zip（可选），反馈仓库地址、安装步骤和验证结果。
