# 蜂群术士资源代办

## 当前状态

- 卡牌大图 PNG 已开始替换，并且代码已经改回“每张牌单独取图”
- `images/powers/` 现在已经修成正常目录，并补了 4 张 `Power` 占位 PNG fallback
- 当前测试结论：不做 `.tres` 也可以正常运行，当前阶段不再把它作为必做项

## 一、卡牌大图 PNG 放置位置

目录：

- `res://mod_starters/AshenHermitMod/images/packed/card_portraits/entomancer/`

当前代码会按“卡牌 ID 小写文件名”自动取图。也就是说，每张牌都应该有自己独立的 PNG。

需要准备的文件：

- `adaptation.png`
- `entomancer_arrogance.png`
- `entomancer_concentrate.png`
- `entomancer_dazing_strike.png`
- `entomancer_defend.png`
- `entomancer_gather.png`
- `entomancer_hive_growth.png`
- `entomancer_hive_guard.png`
- `entomancer_hive_strike.png`
- `entomancer_honey.png`
- `entomancer_poison_sting.png`
- `entomancer_preservation.png`
- `entomancer_purify.png`
- `entomancer_sacrifice_pawn.png`
- `entomancer_spear_throw.png`
- `entomancer_strike.png`
- `entomancer_swarm_focus.png`
- `entomancer_swarm_strike.png`
- `entomancer_unleash_the_hive.png`
- `human_beehive.png`

## 二、Power 相关 PNG 放置位置

目录：

- `res://mod_starters/AshenHermitMod/images/powers/`

这部分不是能力牌卡面，而是 `PowerModel` 可能会读取的额外大图资源。

当前建议一起准备：

- `adaptation_power.png`
- `hive_growth_power.png`
- `human_beehive_power.png`
- `swarm_focus_power.png`

当前这 4 张占位 PNG 已经补上，可以先正常支撑游戏内 `Power` 图标与说明显示。

## 三、命名规则

### 1. 卡牌大图

命名规则：

- `images/packed/card_portraits/entomancer/<卡牌ID小写>.png`

例子：

- `ENTOMANCER_STRIKE` -> `entomancer_strike.png`
- `ADAPTATION` -> `adaptation.png`
- `HUMAN_BEEHIVE` -> `human_beehive.png`

### 2. Power 小图标

命名规则：

- `images/powers/<power_id小写>.png`

例子：

- `ADAPTATION_POWER` -> `adaptation_power.png`
- `HIVE_GROWTH_POWER` -> `hive_growth_power.png`

## 四、当前最优先的后续资源工作

1. 把全部卡牌 PNG 检查完，确认主工程和独立版显示正常
2. 继续按需替换 `images/powers/` 下的 Power PNG
3. 完成后同步到独立版，再测试局内角色脚下状态图标显示
4. 进入下一阶段：角色专属遗物、遗物池、药水池

## 六、同步提醒

- 主工程资源路径：`C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\images`
- 独立版资源路径：`C:\Users\28998\Desktop\AshenHermitMod_standalone\images`

只改主工程图片不够，测试前要确保独立版和游戏目录也拿到最新资源。
