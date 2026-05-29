using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Creatures;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Models;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public static class PvPActionRecorder
    {
        public static List<PvPAction> CurrentTurnQueue = new List<PvPAction>();
        public static bool IsRecording = true; // Turned off when the Dummy is attacking so we don't record the playback!

        public static void Clear()
        {
            CurrentTurnQueue.Clear();
        }
    }

    // 1. RECORD ATTACKS (Replacing your old PvPDamageTrackerPatch)
    [HarmonyPatch(typeof(CombatHistory), "DamageReceived")]
    public static class RecordAttackPatch
    {
        [HarmonyPrefix]
        public static void Prefix(Creature receiver, Creature dealer, DamageResult result)
        {
            if (PvPActionRecorder.IsRecording && receiver.Monster is PvPPlayerMonster && dealer != null && dealer.IsPlayer)
            {
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction
                {
                    Type = "Attack",
                    Amount = result.UnblockedDamage
                });
                MainFile.Logger.Info($"RECORDED: Attack for {result.UnblockedDamage}");
            }
        }
    }

    // 2. RECORD SELF-DAMAGE (e.g., Bloodletting)
    [HarmonyPatch(typeof(Creature), "LoseHpInternal")]
    public static class RecordSelfDamagePatch
    {
        [HarmonyPrefix]
        public static void Prefix(Creature __instance, decimal amount)
        {
            // Only record if the active Player is taking damage during their own turn!
            if (PvPActionRecorder.IsRecording && __instance.IsPlayer)
            {
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction
                {
                    Type = "SelfDamage",
                    Amount = (int)amount
                });
                MainFile.Logger.Info($"RECORDED: SelfDamage for {(int)amount}");
            }
        }
    }

    // 3. RECORD BUFFS AND DEBUFFS (e.g., Bash, Rupture)
    [HarmonyPatch(typeof(PowerModel), "ApplyInternal")]
    public static class RecordPowerPatch
    {
        [HarmonyPrefix]
        public static void Prefix(PowerModel __instance, Creature owner, decimal amount, bool silent)
        {
            if (!PvPActionRecorder.IsRecording) return;

            // Capture the native ModelId directly
            ModelId powerId = __instance.Id;
            int stacks = (int)amount;

            if (owner.Monster is PvPPlayerMonster)
            {
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction { Type = "DebuffOpponent", PowerId = powerId, Amount = stacks });
                MainFile.Logger.Info($"RECORDED: Debuff with ModelId ({stacks}) applied to Opponent.");
            }
            else if (owner.IsPlayer)
            {
                PvPActionRecorder.CurrentTurnQueue.Add(new PvPAction { Type = "SelfBuff", PowerId = powerId, Amount = stacks });
                MainFile.Logger.Info($"RECORDED: Buff with ModelId ({stacks}) applied to Self.");
            }
        }
    }
}