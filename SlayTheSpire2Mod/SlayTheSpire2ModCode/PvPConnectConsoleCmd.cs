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
        public override string Description => "Links your single-player run to an opponent's Steam ID and syncs characters.";
        public override bool IsNetworked => false;

        public override CmdResult Process(Player? issuingPlayer, string[] args)
        {
            if (args.Length == 0) return new CmdResult(success: false, "Provide a SteamID64!");
            ulong id = ulong.Parse(args[0]);

            // 1. Establish the connection target
            PvPNetworkManager.OpponentSteamId = new CSteamID(id);

            // 2. Dynamically grab YOUR character's ID (falls back to ironclad if null)
            string myClass = issuingPlayer?.Character?.Id.Entry?.ToLowerInvariant() ?? "ironclad";

            // 3. Send the Handshake to open the tunnel and sync visuals!
            PvPNetworkManager.SendHandshake(myClass);

            return new CmdResult(success: true, $"Linked to opponent {id}! Handshake sent.");
        }
    }
}