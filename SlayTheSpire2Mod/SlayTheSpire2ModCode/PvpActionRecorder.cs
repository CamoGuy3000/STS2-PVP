using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public static class PvPActionRecorder
    {
        public static List<PvPAction> CurrentTurnQueue = new List<PvPAction>();
        public static bool IsRecording = true;

        public static void Clear()
        {
            CurrentTurnQueue.Clear();
        }
    }

    // REVERTED: Tracking the final post-math damage output
    [HarmonyPatch(typeof(CombatHistory), "DamageReceived")]
    public static class RecordAttackPatch
    {
        [HarmonyPrefix]
        public static void Prefix(Creature receiver, Creature dealer, DamageResult result)
        {
            if (PvPActionRecorder.IsRecording && receiver.Monster is PvPPlayerMonster && dealer != null && dealer.IsPlayer)
            {
                // NOTE: If result has a "TotalDamage" property that includes damage done to block, 
                // use that here so we track the gross damage!
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction { Type = "Attack", Amount = result.UnblockedDamage });
                MainFile.Logger.Info($"RECORDED: Attack for {result.UnblockedDamage}");
            }
        }
    }

    [HarmonyPatch(typeof(PowerModel), "ApplyInternal")]
    public static class RecordPowerPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(PowerModel __instance, Creature owner, decimal amount, bool silent)
        {
            if (!PvPActionRecorder.IsRecording) return true;

            ModelId powerId = __instance.Id;
            int stacks = (int)amount;

            if (owner.Monster is PvPPlayerMonster)
            {
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction { Type = "DebuffOpponent", PowerId = powerId, Amount = stacks });
            }
            else if (owner.IsPlayer)
            {
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction { Type = "SelfBuff", PowerId = powerId, Amount = stacks });
            }

            // Return TRUE so the Dummy physically receives the Vulnerable/Weak visually!
            return true;
        }
    }

    [HarmonyPatch(typeof(Creature), "LoseHpInternal")]
    public static class RecordSelfDamagePatch
    {
        [HarmonyPrefix]
        public static void Prefix(Creature __instance, decimal amount)
        {
            if (PvPActionRecorder.IsRecording && __instance.IsPlayer)
            {
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction { Type = "SelfDamage", Amount = (int)amount });
            }
        }
    }
}