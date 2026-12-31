# Disfigure Combat HUD

适用于 **Disfigure** 的 BepInEx 6（Unity IL2CPP）本地 Mod，当前版本 **0.5.0**。

![Combat HUD preview](Source/CombatHud/preview.png)

## 功能

- DPS 和当前敌人数 HUD，可用 `T` 显示/隐藏。
- mini-boss 头顶血条：330×30 像素（1080p，含 6 px 灰色外边框），绿色填充跟随当前总血量，颜色按总最大生命值从浅绿到深绿做对数渐变；跟随 mini-boss 移动，多部位按所有部位的总生命计算，屏幕内显示且不做墙体遮挡检测。和 HUD 共用 `T` 键开关。
- 击杀敌人时按经验等级概率掉落原版心形拾取物，可用 `R` 开启/关闭。
- `F6` 增加 1 颗心，`Shift+F6` 增加 5 颗心。
- 合作模式下，掉心判定由房主执行；联机时 `R` 和 `F6` 仅房主有效。

## 文档

- [完整功能说明、配置、构建方法和实测记录](CombatHud-README.md)
- [给朋友的安装包使用说明](使用说明.txt)

## 源码与构建

- 源码位于 `Source/CombatHud/`，包含 C# 源码和 `Disfigure.CombatHud.csproj`。
- 需要 .NET SDK 6.0 或更高版本。
- 编译需要游戏目录中已经生成的 `BepInEx\interop\Assembly-CSharp.dll`。
- 在仓库根目录构建：

```powershell
dotnet build .\Source\CombatHud\Disfigure.CombatHud.csproj -c Release -p:GamePath="D:\SteamLibrary\steamapps\common\Disfigure"
```

- 如果整个 `Source\CombatHud` 位于 `<游戏根目录>\Source\CombatHud`，项目会自动识别游戏目录，可以直接在项目目录内执行 `dotnet build`。

## 仓库范围

本仓库只包含复现问题、修改功能和构建所需的源码与说明文档，不包含 BepInEx 加载器、游戏文件、已编译插件 DLL、存档或测试日志。包含 BepInEx 的完整安装包单独发布。
