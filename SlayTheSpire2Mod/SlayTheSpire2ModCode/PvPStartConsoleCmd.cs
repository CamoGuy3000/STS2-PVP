using System.Threading.Tasks;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Encounters;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public class PvPStartConsoleCmd : AbstractConsoleCmd
    {
        public override string CmdName => "pvp_start";
        public override string Args => "<player_role:int>"; // Require a role!
        public override string Description => "Instantly loads the PvP sandbox. Use 1 for Player 1, 2 for Player 2.";
        public override bool IsNetworked => false;

        public override CmdResult Process(Player? issuingPlayer, string[] args)
        {
            if (!RunManager.Instance.IsInProgress) return new CmdResult(success: false, "Start a run first!");
            if (args.Length == 0) return new CmdResult(success: false, "Provide a role! (1 or 2)");

            // --- NEW: THE ENFORCER ---
            if (!PvPNetworkManager.HasReceivedHandshake)
            {
                return new CmdResult(success: false, "Opponent is not ready! Wait for the Handshake to arrive.");
            }

            // Lock in the Role
            PvPNetworkManager.LocalPlayerRole = int.Parse(args[0]);
            MainFile.Logger.Info($"PvP: Starting match as Player {PvPNetworkManager.LocalPlayerRole}");

            PvPEncounterHijackPatch.IsPvPSandbox = true;

            EncounterModel baseEncounter = ModelDb.Encounter<AxebotsNormal>().ToMutable();
            baseEncounter.DebugRandomizeRng();
            Task transitionTask = RunManager.Instance.EnterRoomDebug(RoomType.Monster, MapPointType.Unassigned, baseEncounter);

            return new CmdResult(transitionTask, success: true, "Jumped to PvP Sandbox!");
        }
    }
}