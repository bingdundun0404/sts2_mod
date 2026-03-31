# Ashen Hermit Mod Starter

这个目录是一个最小化的 STS2 新角色 mod 起步模板，目标是先把“角色能被识别、能出现在选择界面、能开局进游戏”这条链路打通。

## 目录说明

- `mod_starters/AshenHermitMod/project.godot`
  - 独立的 Godot mod 工程入口。
- `mod_starters/AshenHermitMod/ashen_hermit_mod.csproj`
  - mod 的 C# 项目文件，程序集名和 pck 名保持一致。
- `mod_starters/AshenHermitMod/mod_manifest.json`
  - STS2 mod 清单，运行时必需。
- `mod_starters/AshenHermitMod/src/AshenHermitModInitializer.cs`
  - mod 初始化入口。
- `mod_starters/AshenHermitMod/src/Models/Characters/AshenHermit.cs`
  - 新角色主类。
- `mod_starters/AshenHermitMod/ashen_hermit_mod/localization/eng/characters.json`
  - 英文本地化。
- `mod_starters/AshenHermitMod/ashen_hermit_mod/localization/zhs/characters.json`
  - 简中文本地化。

## 当前模板的设计

- 角色类名是 `AshenHermit`，对应条目 id 会变成 `CHARACTER.ASHEN_HERMIT`。
- 当前故意复用了铁甲战士的资源路径，避免第一步就被立绘、能量球、营火、商人动画卡住。
- 当前也复用了铁甲战士的卡池、药水池、遗物池与初始卡组，方便先验证流程。

## 在 Godot 里怎么打开

1. 打开 Godot 4.6。
2. 选择 `Import`。
3. 指向 `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\project.godot`。
4. 导入后打开该工程。

## 你第一步最该改的文件

- 角色逻辑主文件：
  - `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\src\Models\Characters\AshenHermit.cs`
- 中文角色文本：
  - `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\zhs\characters.json`
- 英文角色文本：
  - `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\eng\characters.json`
- mod 清单：
  - `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\mod_manifest.json`

## 导出思路

目标产物是同目录下的一对文件：

- `ashen_hermit_mod.pck`
- `ashen_hermit_mod.dll`

之后把它们一起放进游戏可执行文件同级的 `mods` 文件夹即可。

## 下一步建议

先确认这个模板角色能否被游戏识别；确认无误后，再依次替换：

1. 角色名与描述
2. 初始卡组
3. 初始遗物
4. 角色选择图与顶部头像
5. 战斗立绘与能量球
