using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using System.Reflection;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    // Intercept the check that asks if a card is legally playable right now
    [HarmonyPatch(typeof(NCardPlay), "TryPlayCard")]
    public static class PvPBlockHotkeyPatch
    {
        // 1. Pass in the __instance so we can interact with the specific NCardPlay object
        [HarmonyPrefix]
        public static bool Prefix(NCardPlay __instance)
        {
            if (PvPNetworkManager.IsWaitingForOpponent)
            {
                // 2. Call the instance method to safely put the card back in the hand
                // If CancelPlayCard is protected/private, we use Harmony's AccessTools to run it
                MethodInfo cancelMethod = AccessTools.Method(typeof(NCardPlay), "CancelPlayCard");
                if (cancelMethod != null)
                {
                    cancelMethod.Invoke(__instance, null);
                }

                // 3. Return false to tell Harmony to completely SKIP the original TryPlayCard method
                return false;
            }

            // Return true to let the game play the card normally
            return true;
        }
    }
}