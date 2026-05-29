//using HarmonyLib;
//using MegaCrit.Sts2.Core.Models;
//using MegaCrit.Sts2.Core.Helpers; // Added for SceneHelper

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    [HarmonyPatch(typeof(EncounterModel), "ScenePath", MethodType.Getter)]
//    public static class PvPEncounterScenePatch
//    {
//        [HarmonyPrefix]
//        public static bool Prefix(EncounterModel __instance, ref string __result)
//        {
//            if (__instance is PvPEncounter)
//            {
//                // Fix: Using the game's native SceneHelper and the correct "axebots_normal" name!
//                __result = SceneHelper.GetScenePath("encounters/axebots_normal");
//                return false;
//            }
//            return true;
//        }
//    }
//}