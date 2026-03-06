using BepInEx;
using BepInEx.Logging;
using Common;
using Dungeon;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;



[BepInPlugin(Constants.Name, "Anthem#9 Trainer", "1.0.0")]
public class SaveDataPlugin : BaseUnityPlugin
{
    internal static ManualLogSource Log;

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo("SaveData Editor loaded!");

        // 应用Harmony补丁
        var harmony = new Harmony(Constants.Name);
        harmony.PatchAll();
    }
}

[HarmonyPatch(typeof(DungeonData), "DeepCopy")]
public static class DungeonDeepCopyPatch
{
    // __instance 代表调用 DeepCopy 的那个 Dungeon 实例
    // data 是传入的参数
    static void Postfix(DungeonData __instance, DungeonData data)
    {
        if (__instance != null)
        {
            // 检查逻辑
            if (__instance.defaultMaxHp < 500)
            {
                __instance.defaultMaxHp = 500;
            }
            if (__instance.defaultCoin < 1500)
            {
                __instance.defaultCoin = 1500;
            }
            if (__instance.defaultMaxAp < 6)
            {
                __instance.defaultMaxAp = 6;
            }
            if (__instance.defaultKeepGem < 10)
            {
                __instance.defaultKeepGem = 10;
            }
            if (__instance.defaultSkillSlotCount < 4)
            {
                __instance.defaultSkillSlotCount = 4;
            }
        }
    }
}

[HarmonyPatch]
public static class SkillDataPatch
{
    static IEnumerable<MethodBase> TargetMethods()
    {
        // AccessTools 提供了更简洁的方式
        return AccessTools.GetDeclaredConstructors(typeof(SkillData));
    }

    static void Postfix(object __instance)
    {
        // 构造后的统一处理
        if (__instance is SkillData skillData)
        {
            //SaveDataPlugin.Log.LogInfo($"SkillDataPatch Postfix {skillData.level}");
            skillData.level = (skillData.asset?.details?.Count - 1) ?? 0;
        }
    }

}
public static class Constants
{
    public const string Name = "Anthem#9 Trainer";
}