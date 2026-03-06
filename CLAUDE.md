# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 构建命令

```bash
# 构建 WoDiMajiang 项目
msbuild WoDiMajiang\WoDiMajiang.csproj /p:Configuration=Release

# 构建 Anthem#9 项目
msbuild Anthem#9\Anthem#9.csproj /p:Configuration=Release
```

## 架构

### 插件类型

- **WoDiMajiang**: 使用 `BasePlugin` (BepInEx.Unity.IL2CPP) 用于 IL2CPP 编译的 Unity 游戏
- **Anthem#9**: 使用 `BaseUnityPlugin` (BepInEx Core) 用于 Mono/.NET Unity 游戏

### Harmony 补丁模式

**Postfix**: 在方法执行后修改数据。示例：`DungeonDeepCopyPatch` 在 `DeepCopy()` 运行后修改地牢属性。

**Prefix**: 拦截方法并强制返回值。示例：`IsChargePrefix` 强制能量充能始终为 `true`。

**构造函数补丁**: 使用 `AccessTools.GetDeclaredConstructors()` 在对象创建后立即修改。示例：`SkillDataPatch` 在构造后将技能等级设为最大。

### 数据修改策略

使用 `Math.Max(value, minimum)` 模式强制最小值，同时保留已有的更高值。

### 程集引用

两个项目都引用本地 Steam 游戏安装路径的程序集 (`E:\SteamLibrary\steamapps\common\...`)。需要根据你的安装位置更新 `.csproj` 文件中的 `HintPath` 值。

### 初始化

- **BasePlugin** (WoDiMajiang): 重写 `Load()`，使用具体的 `harmony.Patch()` 调用
- **BaseUnityPlugin** (Anthem#9): 使用 `Awake()`，调用 `harmony.PatchAll()` 处理所有标记的类
