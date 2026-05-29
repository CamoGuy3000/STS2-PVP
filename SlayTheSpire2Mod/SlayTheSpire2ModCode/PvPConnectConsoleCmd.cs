using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using Steamworks;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public class PvPConnectConsoleCmd : AbstractConsoleCmd
    {
        public override string CmdName => "pvp_connect";
        public override string Args => "<steam_id:long>";
        public override string Description => "Links your single-player run to an opponent's Steam ID.";
        public override bool IsNetworked => false;

        public override CmdResult Process(Player? issuingPlayer, string[] args)
        {
            if (args.Length == 0) return new CmdResult(success: false, "Provide a SteamID64!");

            ulong id = ulong.Parse(args[0]);
            PvPNetworkManager.OpponentSteamId = new CSteamID(id);

            // Send a dummy 0-damage packet just to force Steam to open the P2P session!
            //PvPNetworkManager.SendAttack(0);

            return new CmdResult(success: true, $"Linked to opponent {id}!");
        }
    }
}