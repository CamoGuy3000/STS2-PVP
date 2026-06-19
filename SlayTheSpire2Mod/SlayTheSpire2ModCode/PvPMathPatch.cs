using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using System.Collections.Generic;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    // 1. Intercept the UI math for a single attack. 
    // This works on the base AttackIntent because GetSingleDamage actually has a code body!
    [HarmonyPatch(typeof(AttackIntent), "GetSingleDamage")]
    public static class PvPMathPatchSingle
    {
        [HarmonyPrefix]
        public static bool Prefix(AttackIntent __instance, IEnumerable<Creature> targets, Creature owner, ref int __result)
        {
            if (owner != null && owner.Monster is PvPPlayerMonster)
            {
                decimal rawDamage = __instance.DamageCalc != null ? __instance.DamageCalc() : 0m;
                __result = (int)rawDamage;
                return false;
            }
            return true;
        }
    }

    // 2. Intercept the UI math for the total damage.
    // CRASH FIX: We MUST target the concrete 'SingleAttackIntent' class here because GetTotalDamage is abstract!
    [HarmonyPatch(typeof(SingleAttackIntent), "GetTotalDamage")]
    public static class PvPMathPatchTotal
    {
        [HarmonyPrefix]
        public static bool Prefix(SingleAttackIntent __instance, IEnumerable<Creature> targets, Creature owner, ref int __result)
        {
            if (owner != null && owner.Monster is PvPPlayerMonster)
            {
                decimal rawDamage = __instance.DamageCalc != null ? __instance.DamageCalc() : 0m;
                int repeats = __instance.Repeats > 0 ? __instance.Repeats : 1;

                __result = (int)rawDamage * repeats;
                return false;
            }
            return true;
        }
    }
}