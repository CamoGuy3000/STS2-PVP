//using System.Threading.Tasks;
//using MegaCrit.Sts2.Core.DevConsole;
//using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
//using MegaCrit.Sts2.Core.Entities.Players;
//using MegaCrit.Sts2.Core.Map;
//using MegaCrit.Sts2.Core.Rooms;
//using MegaCrit.Sts2.Core.Runs;
//using MegaCrit.Sts2.Core.Models;
//using MegaCrit.Sts2.Core.Models.Encounters;

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    public class PvPStartConsoleCmd : AbstractConsoleCmd
//    {
//        public override string CmdName => "pvp_start";
//        public override string Args => "";
//        public override string Description => "Instantly loads the PvP sandbox room.";
//        public override bool IsNetworked => false;

//        public override CmdResult Process(Player? issuingPlayer, string[] args)
//        {
//            if (!RunManager.Instance.IsInProgress) return new CmdResult(success: false, "Start a run first!");

//            // Turn on the network listener!
//            //PvPNetworkManager.Initialize();

//            PvPEncounterHijackPatch.IsPvPSandbox = true;
//            EncounterModel baseEncounter = ModelDb.Encounter<AxebotsNormal>().ToMutable();
//            baseEncounter.DebugRandomizeRng();
//            Task transitionTask = RunManager.Instance.EnterRoomDebug(RoomType.Monster, MapPointType.Unassigned, baseEncounter);

//            return new CmdResult(transitionTask, success: true, "Jumped to PvP Sandbox & Network Listening!");
//        }
//    }

//    // NEW COMMAND: Shoots the custom packet to the other computer!
//    //public class PvPSendPacketCmd : AbstractConsoleCmd
//    //{
//    //    public override string CmdName => "pvp_send";
//    //    public override string Args => "<damage:int>";
//    //    public override string Description => "Broadcasts an attack packet to the other player over the internet.";
//    //    public override bool IsNetworked => false;

//    //    public override CmdResult Process(Player? issuingPlayer, string[] args)
//    //    {
//    //        if (args.Length == 0) return new CmdResult(success: false, "Provide a damage number!");
//    //        int outgoingDamage = int.Parse(args[0]);

//    //        // Construct our custom envelope
//    //        PvPAttackMessage packet = new PvPAttackMessage { Damage = outgoingDamage };

//    //        // Throw it to the MegaCrit NetService to broadcast over Steam P2P!
//    //        RunManager.Instance.NetService.SendMessage(packet);

//    //        return new CmdResult(success: true, $"Sent {outgoingDamage} damage across the network!");
//    //    }
//    //}
//}