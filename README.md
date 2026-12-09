# 蛐蛐透视（CricketReveal）

《太吾绘卷》纪念版 Mod：在「抓蛐蛐」界面直接显示每个草丛/石缝里隐藏的蛐蛐名称，文字颜色代表品阶。

- Mod Id：`CricketReveal`
- 显示名：`蛐蛐透视`
- 作者：BigFatFish
- 仓库：https://github.com/xiangwenbin1994/Taiwu-CricketReveal

## 功能

- 打开抓蛐蛐界面后，每个有蛐蛐的格子只显示蛐蛐名称（例如「青大头」），不显示「三品」等文字。
- 名称颜色按品阶变化：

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

- 空位显示灰色「无」（可在 `config.txt` 中关闭）。
- 文字不参与点击判定，不会挡住草丛/石缝。
- 抓住蛐蛐或关闭界面后文字自动消失。
- 只做显示，不修改游戏数据、不赠送蛐蛐、不改存档。

## 安装

### 方式一：UMM 安装 zip（推荐，和其他 Mod 一致）

1. 关闭游戏。
2. 打开 UnityModManager，进入 **Mods** 标签，点 **Install Mod**，选择 `CricketReveal-1.0.0.zip`；或者直接把 zip 拖到 UnityModManager 窗口。
3. UMM 会解压到：

   ```text
   <游戏目录>\Mods\CricketReveal\Info.json
   <游戏目录>\Mods\CricketReveal\CricketReveal.dll
   <游戏目录>\Mods\CricketReveal\config.txt
   ```

4. 启动游戏，在 UMM 的 Mod 列表中勾选「蛐蛐透视」。

> 不要把 zip 只丢进 `Mods` 文件夹；UMM 不会自动解压。
> 如果之前安装过旧版 zip，请删除重复的 `Mods\Taiwu-CricketReveal`，只保留 `Mods\CricketReveal`。

### 方式二：手动安装

1. 关闭游戏。
2. 把本仓库根目录（`CricketReveal` 文件夹）放到游戏的 `Mods` 目录下，确保结构为：

   ```text
   Mods/CricketReveal/Info.json
   Mods/CricketReveal/CricketReveal.dll
   Mods/CricketReveal/config.txt
   ```

3. 启动游戏，UMM 会识别 `CricketReveal`。如果未自动启用，在 UMM 的 Mod 列表中勾选「蛐蛐透视」。

本仓库已包含编译好的 `CricketReveal.dll`，普通用户不需要自行编译。

## 使用

- 默认开启；`Ctrl + F9` 可临时开关。
- 修改 `config.txt` 后需要重启游戏生效：

```ini
enabled=true        # 是否启用
showEmpty=true      # 空位是否显示「无」
fontSize=28         # 字号，12-48
offsetY=10          # 文字纵向偏移，-100 到 100
debug=false         # 是否在 CricketReveal.log 输出每个格子的名称/品阶数据
```

## 常见问题

- **颜色怎么对应品阶？** Mod 直接调用游戏的 `DateFile.SetColoer(20001 + 品阶)`，与游戏内物品品阶颜色（功法列表/物品名同款）一致。品阶取颜色/部位等级的**最大值**，与游戏 `GetItemDate(itemId, 8)` 一致。例如「正黑宝石头」：颜色等级 2 / 部位等级 4 → 4 → 六品 `#8FBAE7` 淡蓝；「真乌」8 → 二品橙色。`cricketDate[3]` 是游戏抓取判定用的平均值，不用于颜色。
- **Ctrl+F9 没反应？** 该快捷键只在「抓蛐蛐」界面生效；切换时屏幕左上角会出现约 2 秒的 `CricketReveal: ON/OFF` 提示。重启游戏后状态会回到 `config.txt` 里的 `enabled`。
- **fontSize / offsetY 在哪里改？** 修改 `Mods/CricketReveal/config.txt` 中的：
  - `fontSize=28`
  - `offsetY=10`
  保存后需要重启游戏生效。
- **想看调试日志？** 把 `config.txt` 的 `debug=true`，重启游戏并打开抓蛐蛐界面；`Mods/CricketReveal/CricketReveal.log` 会记录每个格子的 `color/part/internal/display/name`。

## 兼容性

- 游戏：《太吾绘卷》纪念版分支，Unity 2018.4.12f1，build 15087254。
- Mod 管理器：UnityModManager 0.12.2。
- 依赖游戏内的 `0Harmony12.dll`。
- 游戏更新后如果 `GetQuquWindow`/`DateFile` API 变化，Mod 会在 `CricketReveal.log` 记录错误并加载失败，不会影响游戏启动。

## 原理

- 用 Harmony Postfix 补丁 `GetQuquWindow.SetGetQuquWindow()`，在该界面生成隐藏蛐蛐数据后读取 `cricketDate`。
- 名称按游戏自身的 `DateFile.GetItemDate(itemId, 0)` 规则拼接。
- 品阶取颜色/部位等级的最大值，与游戏 `GetItemDate(itemId, 8)` 一致；`cricketDate[3]` 是抓取判定用的平均值，不用于颜色。
- 颜色直接使用游戏 `DateFile.SetColoer(20001 + 品阶, 名称, false)`，与游戏物品品阶颜色完全一致（六品淡蓝、二品橙等）；九品使用半透明灰色，`GetGradeColor` 仅作回退。
- 在 `placeImage` 下创建 `UnityEngine.UI.Text`，使用游戏字体和黑色描边。

## 从源码构建

需要本机已安装游戏，并且有可用的解密参考程序集（`Assembly-CSharp.decrypted.dll`）。

```powershell
cd Mods\CricketReveal
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

构建脚本会：

1. 优先使用 `CheatModFix\recovery\Assembly-CSharp.decrypted.dll`。
2. 若没有，调用现有的 `CheatModFix\recovery\02_decrypt.ps1`。
3. 用系统 `csc.exe` 编译 `src\*.cs`。
4. 用 dnlib 静态校验补丁目标和入口方法。
5. 更新 `Mods\UnityModManager.xml`，可选生成 `dist\Taiwu-CricketReveal-1.0.0.zip`。

单元测试：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tests\test.ps1
```

## 卸载

- 在 UMM 中取消勾选「蛐蛐透视」，或删除 `Mods\CricketReveal` 文件夹。
- 本 Mod 不修改游戏本体文件，删除后无残留。

## 免责声明

本 Mod 仅用于单机游戏的便利显示，不修改存档和游戏数据。使用前请自行备份存档；因游戏更新、其他 Mod 冲突或使用方式导致的后果由使用者自行承担。

## License

MIT，见 [LICENSE](LICENSE)。
