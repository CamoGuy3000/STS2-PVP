//using HarmonyLib;
//using MegaCrit.Sts2.Core.Combat;
//using MegaCrit.Sts2.Core.Combat.History;
//using MegaCrit.Sts2.Core.Entities.Creatures;
//using MegaCrit.Sts2.Core.Models;

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    [HarmonyPatch(typeof(CombatHistory), "DamageReceived")]
//    public static class PvPDamageTrackerPatch
//    {
//        public static int DamageDealtThisTurn = 0;

//        [HarmonyPrefix]
//        public static void Prefix(Creature receiver, Creature dealer, DamageResult result)
//        {
//            if (receiver.Monster is PvPPlayerMonster && dealer != null && dealer.IsPlayer)
//            {
//                DamageDealtThisTurn += result.UnblockedDamage;
//                MainFile.Logger.Info($"PvP Tracker: Tallying {result.UnblockedDamage}. Total queued: {DamageDealtThisTurn}");
//            }
//        }
//    }
//}