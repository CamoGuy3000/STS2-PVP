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
        public override string Args => "";
        public override string Description => "Instantly loads the PvP sandbox room.";
        public override bool IsNetworked => false;

        public override CmdResult Process(Player? issuingPlayer, string[] args)
        {
            if (!RunManager.Instance.IsInProgress) return new CmdResult(success: false, "Start a run first!");

            // 1. Activate the Cuckoo Bird hijack
            PvPEncounterHijackPatch.IsPvPSandbox = true;

            // 2. Load the legal Axebots room (which we will intercept)
            EncounterModel baseEncounter = ModelDb.Encounter<AxebotsNormal>().ToMutable();
            baseEncounter.DebugRandomizeRng();
            Task transitionTask = RunManager.Instance.EnterRoomDebug(RoomType.Monster, MapPointType.Unassigned, baseEncounter);

            return new CmdResult(transitionTask, success: true, "Jumped to PvP Sandbox!");
        }
    }
}