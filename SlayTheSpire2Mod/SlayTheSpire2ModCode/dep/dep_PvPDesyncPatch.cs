//using System;
//using HarmonyLib;
//using MegaCrit.Sts2.Core.Multiplayer.Game;
//using MegaCrit.Sts2.Core.GameActions; // Needed for GameAction type

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    // Fix: We provide a Type[] array to tell Harmony EXACTLY which method overload to patch!
//    [HarmonyPatch(typeof(ChecksumTracker), "GenerateChecksum", new Type[] { typeof(string), typeof(GameAction) })]
//    public static class PvPGagChecksumPatch
//    {
//        [HarmonyPrefix]
//        public static bool Prefix()
//        {
//            // If we are in the PvP sandbox, we completely abort the method.
//            // No math is calculated. No comparisons are made. No packets are sent!
//            if (PvPEncounterHijackPatch.IsPvPSandbox)
//            {
//                return false;
//            }

//            // Let normal co-op runs track their checksums
//            return true;
//        }
//    }
//}