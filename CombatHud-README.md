# Disfigure Combat HUD

本地 BepInEx 6（Unity IL2CPP）插件，为 Disfigure 增加 DPS/敌人数 HUD、mini-boss 头顶血条、局内加心、按敌人经验等级概率掉心，并在合作模式下只让房主执行额外的心效果。

## 功能

- **DPS（3 秒滚动窗口）**：读取游戏整局累计伤害的增量，按游戏时间换算成每秒伤害。
- **敌人数量**：读取游戏自己的当前在场敌人数。
- **Mini-boss 头顶血条**：每个 mini-boss 一条；默认 330×30 像素（1080p，含 6 px 灰色外边框）；绿色填充表示当前总血量，填充颜色按总最大生命值做对数渐变（2,500 最浅，900,000 最深）；跟随 mini-boss 移动。多部位 mini-boss 按全部部位的总血量计算。只要血条锚点在屏幕内就显示，不做墙体遮挡判断。
- **T 键**：显示或隐藏 HUD 和 mini-boss 血条；状态保存在配置文件中。
- **R 键**：开启或关闭“击杀敌人掉心”；关闭时立即停止判定。状态会保存。
- **F6**：增加 1 颗心。
- **Shift+F6**：增加 5 颗心。
- **击杀掉心**：会掉经验的敌人死亡时，按该敌人的 `expLevel` 独立判定一次；命中后原地掉落游戏原版的心形拾取物。

有 7 个敌人经验等级，对应 7 档掉心概率：

| 敌人 `expLevel` | 常见来源 | 每次击杀掉心概率 |
|---:|---|---:|
| 1 | 普通敌人 | 0.2% |
| 2 | 普通敌人 | 0.4% |
| 3 | 普通敌人 | 0.6% |
| 4 | 普通敌人和部分 mini-boss | 1% |
| 5 | mini-boss | 5% |
| 6 | mini-boss | 8% |
| 7 | mini-boss | 10% |

说明：`expLevel` 1~4 会出现在普通敌人上，其中 4 级也会出现在部分 mini-boss 上；5~7 出现在 mini-boss 上。大 Boss 另有心血/变异掉落逻辑，不经过这个经验掉落入口。

## 环境

- Disfigure Windows x64，Unity `6000.3.16f1`，IL2CPP
- BepInEx `6.0.0-be.785`（Unity IL2CPP, win-x64）
- 本机测试的游戏 build：`26906167`
- 插件编译目标：`net6.0`
- 版本：`0.5.0`

## 安装

1. 关闭游戏。
2. 将 BepInEx 6 IL2CPP win-x64 安装到游戏根目录。
3. 把 `BepInEx/plugins/CombatHud/Disfigure.CombatHud.dll` 放到游戏根目录下的相同位置。
4. 启动游戏一次，让 BepInEx 生成 `BepInEx\interop`。
5. 查看 `BepInEx\LogOutput.log`，应出现 `Disfigure Combat HUD 0.5.0 loaded`。

卸载本模组：关闭游戏，删除 `BepInEx\plugins\CombatHud\` 文件夹即可。要移除整个加载器（仅在没装其他 Mod 时），再删除整个 `BepInEx` 目录和游戏根目录的 `winhttp.dll`、`doorstop_config.ini`、`.doorstop_version`、`dotnet` 目录。

## 使用

| 按键 | 效果 |
|---|---|
| `T` | 显示/隐藏 HUD 和 mini-boss 血条（只在局内生效；每个玩家独立） |
| `R` | 开启/关闭击杀掉心（局内生效；联机时仅房主可切换） |
| `F6` | 加 1 颗心（单机/房主；联机客户端无效） |
| `Shift+F6` | 加 5 颗心（单机/房主；联机客户端无效） |

HUD 两行文字：

```text
DPS (3s): 1234
Enemies: 37
```

HUD 位于屏幕左侧约 30% 高度处，按分辨率缩放。HUD 在主菜单和角色死亡后隐藏。角色死亡后按键不再生效。

Mini-boss 血条显示在 mini-boss 模型上沿，跟随模型移动；每个 mini-boss 只显示一条血条，多部位 mini-boss 使用各部位当前生命和最大生命的合计值。默认整体尺寸为 330×30 像素（1080p，含 6 px 灰色边框），头顶间距为 5 px。填充颜色按最大总生命值取对数后，从浅绿渐变到深绿，与当前剩余血量无关。只要血条锚点在屏幕内就显示，不检查墙体遮挡。该类血条属于本地 UI，不是世界空间对象。

## 合作模式

- 掉心判定**只由房主执行**。房主命中时，先在本地生成原版心，再调用原版的 `CoopEnemySync.HostOnHeartDropped`，让原版客户端通过其已有的 `HandleHearts` 接收。客户端不参与判定、不自行生成本地心。
- 房主在命中前会把该敌人的 `heartDrop` 设为 `GameManager.heartDrop`，使原版同步保存的是标准心形拾取物。
- 其他玩家可以捡取这颗心；拾取和加心由游戏原版合作逻辑处理。
- 联机时 `R` 只对房主有效；客户端按 `R` 会被忽略。
- 联机时 `F6`/`Shift+F6` 只对房主生效；它们修改房主本地生命，客户端是否看到房主新增的心依赖游戏自己的玩家状态同步。
- `T` 和 HUD 永远是本地 UI，每个玩家可以分别开关。
- mini-boss 血条也是本地 UI：每个客户端需要安装本 Mod 才能看到自己屏幕上的血条；客户端血条使用游戏同步的生命值计算，不影响联机状态。

**验证状态：** 上一轮双人测试中，掉心可以正常出现，但双方都各能拾取一次，说明目前还没有“某个玩家拾取后其他人无法再拾”的跨端消耗逻辑；唯一拾取尚未实现。F6 加心在队友画面中的可见性尚未单独确认。mini-boss 血条目前只在单机环境验证；客户端读取同步血量的分支仍需在有第二名玩家时验收。

## 数据口径

- **DPS**：`RunSessionStats.TotalDamageDealt` 在最近 3 秒内的累计伤害增量除以经过的游戏时间。使用 `Time.time`，暂停时窗口不会消耗；最近 3 秒没有造成伤害时显示 `0`。
- **Enemies**：`GameManager.enemiesOnScreen`。这是游戏自己的当前在场敌人计数，不是严格的摄像机视野裁剪计数。
- **直接加心**：修改 `PlayerStats.maxHealth`，同步 `healthicons`（最大生命、当前生命、心形图标），并通过 `WeaponManager.setCurrentHealth` 同步实际战斗生命。
- **击杀掉心**：挂在 `Enemy.DropEXP`（敌人死亡后的经验掉落路径）上读取 `expLevel`；只处理 1~7 级。同一个父 `Enemy` 在 0.2 秒内只判定一次，避免同一敌人的多个部件重复触发。
- **Mini-boss 血条**：优先从 `GameManager.minibossAliveList` 取 mini-boss，并按 `transform.root` 聚合根节点下的部位；列表为空或缺失时回退到场景中 `Enemy.isMiniBoss` 的扫描结果。单机/房主按各活动部位的 `currentHealth / maxHealth` 求和；客户端按各部位的 `CoopDisplayMaxHealth() * CoopPartHealthFraction()` 求和。头顶锚点取自这些部位所有 MeshRenderer/SkinnedMeshRenderer 包围盒的最高点，再投影到屏幕；不进行墙体或遮挡检测。
- **Mini-boss 血条颜色**：用该组的总最大生命 `H` 计算 `t = clamp((ln(H) - ln(2500)) / (ln(900000) - ln(2500)), 0, 1)`，再按 `t` 在三段绿色（浅绿 → 中绿 → 深绿）之间插值。填充长度仍按 `当前总生命 / 最大总生命` 计算。颜色只取决于总最大生命，不会因为当前掉血而变浅。
- 角色判定：优先读取 `WavedashCoopWorld.IsClientRun` / `IsHostRun`，再用 `CoopEnemySync.ClientActive` / `HostActive` 兜底；都不成立时按单机 `Solo` 处理。
- 单局最大生命的安全上限为 999；达到上限后 F6 加心会被忽略。

## 配置

配置文件：`BepInEx\config\local.disfigure.combathud.cfg`

```ini
[HUD]
Enabled = true
DpsWindowSeconds = 3

[HeartDrops]
Enabled = true
Level1ChancePercent = 0.2
Level2ChancePercent = 0.4
Level3ChancePercent = 0.6
Level4ChancePercent = 1
Level5ChancePercent = 5
Level6ChancePercent = 8
Level7ChancePercent = 10

[MiniBossHealthBars]
Width = 330
Height = 30
Border = 6
ColorMinHealth = 2500
ColorMaxHealth = 900000
```

- `HUD.Enabled`：HUD 和 mini-boss 血条是否显示，也可在局内按 `T` 一起切换。
- `HUD.DpsWindowSeconds`：DPS 滚动窗口秒数，默认 3；运行时会限制在 0.25 到 30 之间。
- `HeartDrops.Enabled`：击杀掉心总开关，也可在局内按 `R` 切换。
- `HeartDrops.LevelNChancePercent`：`expLevel = N` 的敌人每次被击杀时的掉心百分比，限制在 0 到 100 之间。
- `MiniBossHealthBars.Width`：血条宽度，按 1080p 像素计，默认 330，限制在 40 到 400 之间。
- `MiniBossHealthBars.Height`：血条总高度（含灰色边框），按 1080p 像素计，默认 30，限制在 4 到 60 之间。
- `MiniBossHealthBars.Border`：灰色外边框厚度，按 1080p 像素计，默认 6，限制在 1 到 8 之间。0.5.0 只放大了边框和血条，头顶间距仍为 5 px。
- `MiniBossHealthBars.ColorMinHealth`：映射到最浅绿色的总最大生命值，默认 2500。
- `MiniBossHealthBars.ColorMaxHealth`：映射到最深绿色的总最大生命值，默认 900000。
- `MiniBossHealthBars.LayoutVersion`：内部迁移标记（当前为 2），不要手动修改；用于把 0.4.0 的旧尺寸 110/10/2 自动升级为 330/30/6，同时保留手动改过的其他数值。

## 已知限制

- 掉心只对经过 `Enemy.DropEXP` 的 1~7 级敌人生效；大 Boss 的原版心/变异掉落不被替换。
- 掉心的本地预置是原版 `GameManager.heartDrop` 预制体；若其他 Mod 修改了这个预制体，表现会随它变化。
- 联机同步依赖游戏原版的合作模式网络入口；目前双人测试确认掉心可出现且双方各能拾取一次，唯一拾取、F6 同步可见性尚未完成。
- mini-boss 血条只显示 mini-boss，不会替换最终 Boss 原有血条；普通敌人不显示该血条。
- mini-boss 血条的客户端血量显示尚未在双人环境验证；原版客户端未安装本 Mod 时也不会看到血条。
- 绿色渐变的参考范围默认按 Nightmare 单机实测的 2,500~900,000 总最大生命标定；如果联机人数、难度或其他 Mod 让生命值超过范围，颜色会裁剪到最浅/最深端点。可以在配置里修改两个参考值。
- 加心、掉心属于作弊行为。本插件不修改分数、排行榜或成就上传逻辑，请不要在需要公平记录的局里使用。
- 英文 HUD/提示标签，避免 IMGUI 中文字体问题。
- 没有专门的设置面板；功能通过按键和配置文件控制。
- 游戏更新后，游戏类型、字段或方法可能变化，需要重新编译并测试。
- 未安装/未测试其他 Mod。R 键与社区 Mod 的 F4/F5/F7/F8 不冲突。

## 构建

构建需要：

- .NET SDK 6.0 或更高版本。使用较新的 SDK 首次编译时，可能需要联网还原 .NET 6 targeting pack。
- 一个已经安装 BepInEx 并启动过一次的游戏根目录，其中存在 `BepInEx\interop\Assembly-CSharp.dll`。

如果源码位于游戏根目录下（例如 `<游戏根目录>\Source\CombatHud`），项目会自动向上查找并识别游戏根目录：

```powershell
dotnet build .\Disfigure.CombatHud.csproj -c Release
```

如果源码不在游戏目录内，必须用 `GamePath` 指定游戏根目录：

```powershell
dotnet build .\Disfigure.CombatHud.csproj -c Release -p:GamePath="D:\SteamLibrary\steamapps\common\Disfigure"
```

编译并自动复制到 `BepInEx\plugins\CombatHud\`：

```powershell
dotnet build .\Disfigure.CombatHud.csproj -c Release -p:GamePath="D:\SteamLibrary\steamapps\common\Disfigure" -p:Deploy=true
```

也可以用环境变量 `DISFIGURE_GAME_PATH` 指定游戏根目录。`GamePath` 应指向包含 `Disfigure.exe` 和 `BepInEx` 的目录。

## 实测记录

测试日期：2026-12-25、2026-12-30、2026-12-31，游戏 build `26906167`，BepInEx `be.785`。

### 0.1.0 HUD / 直接加心

- 局内 HUD 显示 `DPS (3s)` 和 `Enemies`，敌人数量随刷怪变化。
- 停火 5 秒后 DPS 回落到 `0`。
- 按 `T` 隐藏和再次显示 HUD，配置写入 `Enabled = true/false`。
- `F6`：最大生命 `6 -> 7`，当前生命 `6 -> 7`，血条从 6 颗心变为 7 颗心。
- `Shift+F6`：最大生命 `7 -> 12`，当前生命 `7 -> 12`，血条变为 12 颗心。
- 暂停菜单的“最大生命值”显示为 12，确认游戏实际接受了加心结果；受到攻击后血条和当前生命正常减少。
- 重新启动游戏并开始新局后，生命恢复为基础 6 颗心。
- 角色死亡后 HUD 隐藏，日志出现 `Run ended.`。

### 0.2.0 击杀掉心 / R 开关

- 日志出现 `Heart-drop patch applied.`，说明 Harmony 补丁成功挂上 `Enemy.DropEXP`。
- 局内按 `R`：日志依次出现 `Heart drops disabled.` / `Heart drops enabled.`，屏幕上分别显示红色 `Heart drops: OFF` 和绿色 `Heart drops: ON`。
- 临时把 1~7 级概率全部设为 100% 后，击杀 `expLevel=1` 的 `0enemyv2(Clone)` 记录到掉心日志，并在画面中看到对应的原版心形拾取物落在地上。
- 测试完成后已把配置恢复为正式概率（0.2/0.4/0.6/1/5/8/10%）。

### 0.3.0 合作模式适配后单机回归

- 角色识别日志为 `Run detected (Solo).`。
- 按 `R`：`Heart drops disabled.` / `Heart drops enabled.` 正常。
- 临时 100% 概率下，`expLevel=1` 掉心日志中 `role=Solo`、`synced=False`，本地心形拾取物正常生成。
- 测试后已恢复正式概率与测试前存档。

### 2026-12-30 双人初步测试

- 多人模式下掉心可以正常出现。
- 两名玩家都可以各拾取一次；尚未实现“一个玩家拾取后其他客户端的心同步消失”。
- 唯一拾取和 F6 加心联机可见性仍待后续版本实现/验证。

### 0.4.0 Mini-boss 头顶血条

- 地图 2 单部位 mini-boss `map2miniboss0`：正常显示一条满血血条。
- 地图 2 多部位 mini-boss `map2miniboss2`：同一根节点下 3 个 Enemy 部位（主体 2000，左右部位各 400，合计 2800），只显示一条血条。
- 临时只把主体当前生命降到 1000、左右部位保持 400 时，绿色填充宽度从 106 像素变为 68 像素，和 `(1000 + 400 + 400) / 2800 ≈ 64.3%` 一致，确认进行了部位求和而不是只看主体。
- 灰色外边框、绿色填充正常；按 `T` 可以同时隐藏和恢复 HUD 与血条。
- 场景中的普通敌人没有显示血条；最终 Boss 没有专门验证。
- 测试使用临时探测插件生成 mini-boss，测试完成后已从游戏插件目录移除；存档已恢复。
- 客户端血条和双人同步血量尚未实测。

### 0.5.0 血条放大、对数绿色渐变和配置迁移

- 采集了 35 个 Nightmare 单机 mini-boss 的总最大生命值（按当前实际生成值合计所有活动部位）：Map 1 为 2,500~500,000，Map 2 为 2,750~900,000，Map 3 为 3,500~400,000；跨地图范围为 2,500~900,000，最高是 Map 2 的三部位 mini-boss 合计 900,000。
- 0.4.0 的旧配置 `110/10/2` 成功自动迁移为 `330/30/6`，并写入颜色范围 2,500/900,000 和 `LayoutVersion = 2`；手动改过的其他设置未被覆盖。
- 在 Map 2 Nightmare 同一局中生成 2,750 血的 `map2miniboss0` 和 900,000 血的 `map2miniboss9`（三部位）：
  - 血条外层宽度 330 px、高度 30 px；绿色填充宽度 318 px、高度 18 px，对应左右上下各 6 px 灰色边框，头顶间距保持 5 px。
  - 2,750 血 mini-boss 的填充实测为浅绿 `(183, 241, 176)`；900,000 血 mini-boss 的填充实测为深绿 `(8, 77, 28)`。两者分别接近配置的浅绿端点和深绿端点，符合对数映射。
  - 按 `T` 关闭后两只 mini-boss 的血条消失，再按一次恢复。
- 测试日志无异常；测试存档已恢复，临时探测插件已移除。
- 客户端（队友安装 Mod 后）的颜色和血量同步仍未双人实测。

## 实现参考

- [Buff Tracker](https://github.com/nks21may/disfigure-mods)：BepInEx 6 IL2CPP HUD、IMGUI 文字阴影和 Input System 按键读取方式。
- [Sandbox Mode](https://github.com/Purpledudr/Disfigure-Mod-Manager)：`PlayerStats` / `healthicons` 的生命值和心形图标同步流程。
- [Run Save & Quit](https://github.com/Purpledudr/Disfigure-Mod-Manager/tree/main/RunCheckpoint)：使用 `GameManager.heartDrop` 生成心形拾取物的既有示例。
