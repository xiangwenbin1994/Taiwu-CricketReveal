# 蛐蛐透视（CricketReveal）1.1.10

《太吾绘卷》纪念版 Mod：在「抓蛐蛐」界面直接显示每个草丛/石缝里隐藏的蛐蛐名称，文字颜色代表品阶；1.1.0 增加隐藏福缘编辑和禁止促织王变身，1.1.3 绕过非促织高品池，1.1.4 在 `GetItem` 层过滤 `GetQuqu` 10% 分支额外给出的非促织，1.1.5 修复 1.1.4 的 Harmony 参数名错误导致 UMM 红灯，1.1.6 直接在高品王点 IL 层把非促织 GetItem 替换为 GetQuqu，1.1.7 在调用 GetQuqu 前补上一品颜色/部位；1.1.10 移除高品 Prefix 中 startGetQuqu/startFirstTime 的提前返回，1.1.9 恢复高品 GetQuqu Prefix 并保留已删除的 GetItem 过滤器，避免把真实高品 itemId 替换成 10000 导致 0/0 促织。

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
- UMM 的「蛐蛐透视」栏目下新增：
  - 「隐藏福缘（getQuquTrun，全局）」显示/修改，直接影响高品/促织王概率；
  - 「禁止促织王变身（三尾/纺织娘）」开关：
  - 关闭普通抓取里的 10% 非促织替换；
  - 1.1.3 起，高品王点（`GetQuquButton`）不再从 `[101]` 非促织候选池里随机，而是直接调用正常的 `GetQuqu(index)`，用该王点的颜色/部位 + 当前隐藏福缘生成真正的蛐蛐。
- 1.1.4 起，普通 `GetQuqu` 的 10% 分支即使同时给出了原蛐蛐和非促织，也会在 `GetItem` 层把非促织条目删掉/替换掉，只保留原蛐蛐。日志会出现 `Catch filter: list kept type ...` 或 `Catch filter: replace itemId ...`。
- **注意：1.1.x 会修改当前存档中的全局 `getQuquTrun`，使用前请备份存档。**

### 关于「隐藏福缘」

反编译 `GetQuquWindow.SetGetQuquWindow` 后确认，决定高品概率的不是人物属性，而是全局值：

```text
有效福缘 = DateFile.getQuquTrun - 50
           + storyBuffs[-7] - storyDebuffs[-7]

高品概率 ≈ cricketDate[颜色][8] × 有效福缘
```

所以 UMM 面板里改的是 `getQuquTrun`；标签注明「全局」，不是某个角色身上的隐藏属性。

## 安装

### 方式一：UMM 安装 zip（推荐，和其他 Mod 一致）

1. 关闭游戏。
2. 打开 UnityModManager，进入 **Mods** 标签，点 **Install Mod**，选择 `CricketReveal-1.1.10.zip`；或者直接把 zip 拖到 UnityModManager 窗口。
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

- 默认开启；`Ctrl + F9` 可临时开关蛐蛐名称显示。
- 按 `Ctrl + F10` 打开 UMM，点「蛐蛐透视」：
  - **隐藏福缘**：显示当前 `getQuquTrun` 和有效福缘；输入新值后点「应用」；「恢复 50」回到默认。值越高，高品/促织王概率越高。
  - **禁止促织王变身**：勾选后：
  - 普通抓取的 10% 分支不再保留非促织结果；`GetItem` 会过滤/替换成原蛐蛐；
  - 高品王点不再走 `[101]` 非促织池，而是直接调用 `GetQuqu(index)` 生成真正的蛐蛐，避免「反生名 → 竹蛉/油葫芦」。 
- 修改 `config.txt` 后需要重启游戏生效；UMM 面板里的开关会立即生效并写入配置：

```ini
enabled=true            # 是否启用
showEmpty=true          # 空位是否显示「无」
fontSize=28             # 字号，12-48
offsetY=10              # 文字纵向偏移，-100 到 100
debug=false             # 是否在 CricketReveal.log 输出每个格子的名称/品阶数据
disablePolymorph=false  # 是否禁止促织王变身（三尾/纺织娘）
```

## 常见问题

- **颜色怎么对应品阶？** Mod 直接调用游戏的 `DateFile.SetColoer(20001 + 品阶)`，与游戏内物品品阶颜色（功法列表/物品名同款）一致。品阶取颜色/部位等级的**最大值**，与游戏 `GetItemDate(itemId, 8)` 一致。例如「正黑宝石头」：颜色等级 2 / 部位等级 4 → 4 → 六品 `#8FBAE7` 淡蓝；「真乌」8 → 二品橙色。`cricketDate[3]` 是游戏抓取判定用的平均值，不用于颜色。
- **Ctrl+F9 没反应？** 该快捷键只在「抓蛐蛐」界面生效；切换时屏幕左上角会出现约 2 秒的 `CricketReveal: ON/OFF` 提示。重启游戏后状态会回到 `config.txt` 里的 `enabled`。
- **fontSize / offsetY 在哪里改？** 修改 `Mods/CricketReveal/config.txt` 中的：
  - `fontSize=28`
  - `offsetY=10`
  保存后需要重启游戏生效。
- **想看调试日志？** 把 `config.txt` 的 `debug=true`，重启游戏并打开抓蛐蛐界面；`Mods/CricketReveal/CricketReveal.log` 会记录每个格子的 `color/part/internal/display/name`。
- **隐藏福缘改了没效果？** 它是全局 `DateFile.getQuquTrun`，不是人物属性；改完后 UMM 面板的「当前值」应立即变化。它还会在每次抓蛐蛐后按抓到蛐蛐的资质变化，所以可以再次「读取当前值」/「应用」。
- **禁止变身开关在哪？** UMM → 「蛐蛐透视」面板底部的复选框；勾选后立即生效，不需要重启。它只影响 `GetQuqu` 的 10% 变身判定，不影响普通蛐蛐属性或受伤判定。
- **UMM 面板没出现？** 当前版本通过反射挂 UMM 的 `OnGUI`；若日志提示 `SettingsGUI` 未挂上，重启一次游戏，或确认 UMM 0.12.2 正常加载。主显示功能不受影响。

## 兼容性

- 游戏：《太吾绘卷》纪念版分支，Unity 2018.4.12f1，build 15087254。
- Mod 管理器：UnityModManager 0.12.2。
- 依赖游戏内的 `0Harmony12.dll`。
- 1.1.0/1.1.3 通过反射读写 `DateFile.getQuquTrun`，并通过 Transpiler 修改 `GetQuqu` 的 10% 变身阈值；1.1.3 另外用 Prefix 绕过 `GetQuquButton` 的高品王点 `[101]` 非促织池，反射调用私有 `GetQuqu`。游戏更新后如果字段/方法/IL 模式变化，会在 `CricketReveal.log` 记录，并保留其他功能。
- UMM 面板通过反射挂 `ModEntry.OnGUI`/`OnSaveGUI`，不新增 UMM 程序集依赖。

## 原理

- 用 Harmony Postfix 补丁 `GetQuquWindow.SetGetQuquWindow()`，在该界面生成隐藏蛐蛐数据后读取 `cricketDate`。
- 名称按游戏自身的 `DateFile.GetItemDate(itemId, 0)` 规则拼接。
- 品阶取颜色/部位等级的最大值，与游戏 `GetItemDate(itemId, 8)` 一致；`cricketDate[3]` 是抓取判定用的平均值，不用于颜色。
- 颜色直接使用游戏 `DateFile.SetColoer(20001 + 品阶, 名称, false)`，与游戏物品品阶颜色完全一致（六品淡蓝、二品橙等）；九品使用半透明灰色，`GetGradeColor` 仅作回退。
- 在 `placeImage` 下创建 `UnityEngine.UI.Text`，使用游戏字体和黑色描边。
- 1.1.0 用 Harmony Transpiler 把 `GetQuqu` 中 `Random.Range(0,100) < 10` 的阈值 10 替换为运行时值：开关关闭返回 10，开启返回 0。
- 1.1.3 用 Harmony Prefix 拦住 `GetQuquButton` 的高品王点分支；开关开启时跳过 `[101]` 非促织池，反射调用私有 `GetQuqu(index)`，再用正常的颜色/部位 + 隐藏福缘生成蛐蛐。
- 1.1.4 用 `GetQuqu` 的 Prefix/Postfix 标记抓取上下文和该地点的正常蛐蛐 itemType；再给 `DateFile.GetItem(List<int[]>)` 加 Prefix 删除非正常蛐蛐条目，给 `DateFile.GetItem(int)` 加 Prefix 替换非正常 itemId，解决「原蛐蛐 + 大黄蛉/三尾」同时入包的问题。
- 1.1.5 修复 1.1.4 的 Harmony 绑定错误：`GetItem` 列表重载的参数名实际是 `itemId`，不是 `items`；1.1.4 因此加载失败、UMM 红灯。1.1.5 已改为 `itemId`。
- 1.1.0/1.1.3 用反射读写 `DateFile.getQuquTrun`，并读取 `storyBuffs[-7]`/`storyDebuffs[-7]` 计算有效福缘。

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
5. 更新 `Mods\UnityModManager.xml`，生成 `dist\CricketReveal-1.1.10.zip`。

单元测试：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tests\test.ps1
```

## 卸载

- 在 UMM 中取消勾选「蛐蛐透视」，或删除 `Mods\CricketReveal` 文件夹。
- 本 Mod 不修改游戏本体文件，删除后无残留。

## 免责声明

本 Mod 仅用于单机游戏。蛐蛐名称显示本身不改数据；1.1.x 的「隐藏福缘」会修改当前存档中的全局 `getQuquTrun`，「禁止变身」会改变抓蛐蛐的随机判定（普通 10% 分支的物品过滤 + 高品王点改为正常 GetQuqu）。使用前请自行备份存档；因游戏更新、其他 Mod 冲突或使用方式导致的后果由使用者自行承担。

## License

MIT，见 [LICENSE](LICENSE)。





