# Unity Game Plugins

这是一个 Unity 游戏插件集合，使用 [BepInEx](https://github.com/BepInEx/BepInEx) 框架和 [Harmony](https://github.com/pardeike/Harmony) 库开发的游戏修改器。

## 项目包含

### 1. WoDiMajiang - 我在地牢打麻将

基于 BepInEx Unity IL2CPP 的插件，用于《我在地牢打麻将》游戏的修改器。

**功能特性：**
- 修改游戏配置数值
  - 灵用槽位数量（最少 8 个）
  - 胡牌槽位数量（最少 50 个）
  - 换牌回合总数（最少 6 次）
  - 初始换牌次数（最少 6 次）
  - 灵魂最大值（最少 200）
- 强制能量永远处于充能状态

**技术栈：**
- BepInEx Unity IL2CPP
- Harmony 2.x
- C# .NET Framework 4.7.2

**使用说明：**
1. 编译项目生成 `WoDiMajiang.dll`
2. 将 DLL 文件复制到游戏的 `BepInEx\plugins\Trainer\` 目录
3. 启动游戏即可自动加载插件

### 2. Anthem#9 - 第九圣诗 游戏训练器

基于 BepInEx 的插件，用于《第九圣诗》游戏的修改器。

**功能特性：**
- 修改地牢数据
  - 最大生命值（最少 500）
  - 金币（最少 1500）
  - 最大 AP（最少 6）
  - 保留宝石（最少 10）
  - 技能槽位数量（最少 4）
- 自动将技能等级设置为最大

**技术栈：**
- BepInEx Core
- Harmony 2.x
- C# .NET Framework 4.7.2

## 开发环境要求

- Visual Studio 2017 或更高版本
- .NET Framework 4.7.2
- Unity 游戏的安装副本（用于引用游戏程序集）

## 构建项目

### 使用 Visual Studio

1. 打开 `UnityGamePlugins.slnx` 解决方案文件
2. 选择 Debug 或 Release 配置
3. 点击"生成解决方案"或按 F6

### 使用命令行

```bash
# 构建 WoDiMajiang 项目
msbuild WoDiMajiang\WoDiMajiang.csproj /p:Configuration=Release

# 构建 Anthem#9 项目
msbuild Anthem#9\Anthem#9.csproj /p:Configuration=Release
```

## 注意事项

- 项目中的程序集引用路径指向本地 Steam 游戏安装目录，需要根据实际情况修改路径
- 这些插件仅用于学习和研究目的
- 使用游戏修改器可能影响游戏体验，请谨慎使用

## 依赖项

- [BepInEx](https://github.com/BepInEx/BepInEx) - Unity 游戏插件框架
- [Harmony](https://github.com/pardeike/Harmony) - 方法替换和补丁库
- [Il2CppInterop](https://github.com/BepInEx/Il2CppInterop) - IL2CPP 互操作支持

## 许可证

本项目仅供学习和研究使用。

## 贡献

欢迎提交问题和改进建议。
