using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Monsters;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    // Hijack the base game's Axebots encounter
    [HarmonyPatch(typeof(AxebotsNormal), "GenerateMonsters")]
    public static class PvPEncounterHijackPatch
    {
        // A toggle so we don't accidentally replace all Axebots in a normal playthrough!
        public static bool IsPvPSandbox = false;

        [HarmonyPrefix]
        public static bool Prefix(ref IReadOnlyList<(MonsterModel, string?)> __result)
        {
            if (IsPvPSandbox)
            {
                MainFile.Logger.Info("PvP Hijack: Replacing Axebots with PvP Dummy!");

                // Swap the monster, but keep the "front" slot so the hitbox aligns perfectly
                __result = new (MonsterModel, string?)[]
                {
                    (ModelDb.Monster<PvPPlayerMonster>().ToMutable(), "front")
                };

                return false; // Skip the original Axebot spawning
            }
            return true;
        }
    }
}