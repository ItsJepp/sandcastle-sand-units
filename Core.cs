using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(SandcastleUnits.Core), "SandcastleUnits", "1.0.0", "Jepp", null)]
[assembly: MelonGame("BubblebirdStudio", "Sandcastle")]

namespace SandcastleUnits
{
    public class Core : MelonMod
    {
        public static string DisplayText = "Sand Moved: -";

        public override void OnGUI()
        {
            GUI.Box(new Rect(15, 240, 320, 45), "");
            GUI.Label(new Rect(25, 245, 300, 35), $"<size=24><color=yellow><b>{DisplayText}</b></color></size>");
        }
    }

    [HarmonyPatch(typeof(GameProfile.Stats), nameof(GameProfile.Stats.SandMoved), MethodType.Setter)]
    public class SandMovedPatch : MelonMod
    {
        public static void Postfix(GameProfile.Stats __instance, ref float value)
        {
            Core.DisplayText = $"Sand Moved: {value}";
        }
    }

    [HarmonyPatch(typeof(GameProfile), nameof(GameProfile.Load))]
    public class StatsLoadedPatch : MelonMod
    {
        public static void Postfix(GameProfile __instance)
        {
            Core.DisplayText = $"Sand Moved: {__instance.stats.sandMoved}";
        }
    }
}