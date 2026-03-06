using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MaJiang;
using MaJiang.GM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

[BepInPlugin("Majiang.Trainer", "Majiang Trainer", "1.0.0")]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        // 编码设置
        System.Console.OutputEncoding = System.Text.Encoding.UTF8;

        var harmony = new Harmony("Majiang.Trainer");

        // 策略：Patch 一个更高级、只在初始化时运行一次的类
        // 日志显示 GlobalDataCenter 在首页会执行 Awake
        var targetMethod = AccessTools.Method(typeof(GlobalDataCenter), "DoUpdateValuesFormSaver");

        if (targetMethod != null)
        {
            // 使用 Postfix，确保在存档读取完之后，我们再强行改回去
            harmony.Patch(targetMethod, postfix: new HarmonyMethod(typeof(Plugin), nameof(OnAfterLoadSaver)));
            Log.LogInfo("已成功 Hook 存档恢复方法，数值将被强制锁定！");
        }

        var chargeMethod = AccessTools.Method(typeof(MengPoSkillEffectController), "get_IsCharge");
        if (chargeMethod != null)
        {
            harmony.Patch(chargeMethod, prefix: new HarmonyMethod(typeof(Plugin), nameof(IsChargePrefix)));
            Log.LogInfo("已成功 Hook IsCharge，现在能量将永远处于充能状态！");
        }
    }

    // 当全局数据中心初始化时执行
    public static void OnAfterLoadSaver()
    {
        var myNewConfig = GameManager.Instance.GameConfig;

        myNewConfig.lingYongSlotNum = Math.Max(myNewConfig.lingYongSlotNum, 8);
        myNewConfig.huPaiSlotsCount = Math.Max(myNewConfig.huPaiSlotsCount, 50);
        myNewConfig.swapPaiTurnTotal = Math.Max(myNewConfig.swapPaiTurnTotal, 6);
        myNewConfig.initSwapPaiTotal = Math.Max(myNewConfig.initSwapPaiTotal, 6);
        myNewConfig.soulMax = Math.Max(myNewConfig.soulMax, 200);
        System.Console.WriteLine($"[MajiangTrainer] 捕获到配置资源: {myNewConfig.name}，修改已应用！");
    }

    public static bool IsChargePrefix(ref bool __result)
    {
        // 强制将结果设为 true
        __result = true;

        // 返回 false 表示拦截（Skip）原方法的执行
        // 因为原方法是从内存偏移量读取，我们直接给结果，所以不需要执行原逻辑
        return false;
    }
}