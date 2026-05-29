using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    // Intercepts the UI Name (what shows up above the health bar)
    [HarmonyPatch(typeof(Creature), "Name", MethodType.Getter)]
    public static class PvPNamePatch
    {
        [HarmonyPrefix]
        public static bool Prefix(Creature __instance, ref string __result)
        {
            if (__instance.Monster is PvPPlayerMonster)
            {
                __result = "Opponent";
                return false; // Skip the localization check entirely
            }
            return true;
        }
    }

    // Intercepts the internal LogName (what crashed your Action Queue!)
    [HarmonyPatch(typeof(Creature), "LogName", MethodType.Getter)]
    public static class PvPLogNamePatch
    {
        [HarmonyPrefix]
        public static bool Prefix(Creature __instance, ref string __result)
        {
            if (__instance.Monster is PvPPlayerMonster)
            {
                __result = "PvP_Dummy_Log";
                return false; // Skip the localization check entirely
            }
            return true;
        }
    }
}