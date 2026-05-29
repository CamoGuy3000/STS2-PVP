using System;
using System.Linq;
using HarmonyLib;
using Steamworks;
using MegaCrit.Sts2.Core.Combat;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    // Using your exact fix! We removed the '.Game' from the namespace.
    [HarmonyPatch("MegaCrit.Sts2.Core.Multiplayer.NetSingleplayerGameService", "Update")]
    public static class PvPNetworkManager
    {
        public static CSteamID? OpponentSteamId;
        public static int IncomingDamageBuffer = 0;
        private static Callback<P2PSessionRequest_t> _p2pRequest;

        public static void Initialize()
        {
            _p2pRequest = Callback<P2PSessionRequest_t>.Create(OnP2PRequest);
            MainFile.Logger.Info("PvP Network Manager Initialized!");
        }

        private static void OnP2PRequest(P2PSessionRequest_t request)
        {
            MainFile.Logger.Info($"[?] P2P REQUEST: Received connection request from {request.m_steamIDRemote.m_SteamID}");
            if (OpponentSteamId.HasValue && request.m_steamIDRemote == OpponentSteamId.Value)
            {
                SteamNetworking.AcceptP2PSessionWithUser(request.m_steamIDRemote);
                MainFile.Logger.Info($"[SUCCESS] PvP: Accepted P2P session from {request.m_steamIDRemote.m_SteamID}");
            }
        }

        [HarmonyPostfix]
        public static void Postfix()
        {
            // 1. Force Steam callbacks to process (Crucial for receiving OnP2PRequest)
            SteamAPI.RunCallbacks();

            // 2. Read incoming packets
            if (!OpponentSteamId.HasValue) return;

            uint size;
            while (SteamNetworking.IsP2PPacketAvailable(out size, 0))
            {
                byte[] buffer = new byte[size];
                uint bytesRead;
                CSteamID remoteId;

                if (SteamNetworking.ReadP2PPacket(buffer, size, out bytesRead, out remoteId, 0))
                {
                    MainFile.Logger.Info($"[2] PvP RECEIVED PACKET: Got raw packet from {remoteId.m_SteamID}!");

                    if (remoteId == OpponentSteamId.Value && size >= 4)
                    {
                        int dmg = BitConverter.ToInt32(buffer, 0);
                        IncomingDamageBuffer += dmg;
                        MainFile.Logger.Info($"[3] PvP UNPACKED: Added {dmg} damage to buffer. Total Buffer: {IncomingDamageBuffer}");

                        CombatState state = CombatManager.Instance.DebugOnlyGetState();
                        var dummyNode = state?.Enemies.FirstOrDefault(e => e.Monster is PvPPlayerMonster);
                        if (dummyNode != null)
                        {
                            ((PvPPlayerMonster)dummyNode.Monster).UpdateIntentInstantly();
                        }
                    }
                }
            }
        }

        public static void SendAttack(int damage)
        {
            if (!OpponentSteamId.HasValue) return;

            byte[] data = BitConverter.GetBytes(damage);

            // Capture whether Steam actually accepted the packet for routing
            bool success = SteamNetworking.SendP2PPacket(OpponentSteamId.Value, data, (uint)data.Length, EP2PSend.k_EP2PSendReliable, 0);

            if (success)
            {
                MainFile.Logger.Info($"[1] PvP SENDING PACKET: {damage} damage sent to {OpponentSteamId.Value.m_SteamID}");
            }
            else
            {
                MainFile.Logger.Error($"[ERROR] PvP Steam rejected the packet to {OpponentSteamId.Value.m_SteamID}! Is your Steam set to Offline/Invisible?");
            }
        }
    }
}