using System;
using System.Linq;
using HarmonyLib;
using Steamworks;
using Godot; // Added for the UI Blocker
using MegaCrit.Sts2.Core.Combat;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    [HarmonyPatch("MegaCrit.Sts2.Core.Multiplayer.NetSingleplayerGameService", "Update")]
    public static class PvPNetworkManager
    {
        public static CSteamID? OpponentSteamId;

        // NEW LOCKSTEP VARIABLES
        public static int LocalPlayerRole = 1;
        public static int IncomingDamageBuffer = 0;
        public static bool OpponentTurnReady = false;
        private static CanvasLayer _waitScreenOverlay;

        private static Callback<P2PSessionRequest_t> _p2pRequest;

        public static void Initialize()
        {
            _p2pRequest = Callback<P2PSessionRequest_t>.Create(OnP2PRequest);
            MainFile.Logger.Info("PvP Network Manager Initialized!");
        }

        private static void OnP2PRequest(P2PSessionRequest_t request)
        {
            if (OpponentSteamId.HasValue && request.m_steamIDRemote == OpponentSteamId.Value)
            {
                SteamNetworking.AcceptP2PSessionWithUser(request.m_steamIDRemote);
                MainFile.Logger.Info($"[SUCCESS] PvP: Accepted P2P session.");
            }
        }

        [HarmonyPostfix]
        public static void Postfix()
        {
            SteamAPI.RunCallbacks();
            if (!OpponentSteamId.HasValue) return;

            uint size;
            while (SteamNetworking.IsP2PPacketAvailable(out size, 0))
            {
                byte[] buffer = new byte[size];
                uint bytesRead;
                CSteamID remoteId;

                if (SteamNetworking.ReadP2PPacket(buffer, size, out bytesRead, out remoteId, 0))
                {
                    // JSON packets are much larger than 4 bytes, so we filter out 0-damage handshakes
                    if (remoteId == OpponentSteamId.Value && size > 4)
                    {
                        PvPPacket packet = PvPPacket.Deserialize(buffer);

                        CombatState state = CombatManager.Instance.DebugOnlyGetState();
                        var dummyNode = state?.Enemies.FirstOrDefault(e => e.Monster is PvPPlayerMonster);
                        if (dummyNode == null) continue;

                        IncomingDamageBuffer = packet.Damage;
                        OpponentTurnReady = true;

                        MainFile.Logger.Info($"[3] PvP UNPACKED: Opponent locked in {packet.Damage} damage.");

                        // If P2 was stalled on Turn 1, free them!
                        HideWaitScreen();

                        // Force the UI to instantly draw the dagger
                        ((PvPPlayerMonster)dummyNode.Monster).UpdateIntentInstantly();
                    }
                }
            }
        }

        public static void SendAttack(int damage)
        {
            if (!OpponentSteamId.HasValue) return;

            PvPPacket payload = new PvPPacket { SenderRole = LocalPlayerRole, Damage = damage };
            byte[] data = payload.Serialize();

            bool success = SteamNetworking.SendP2PPacket(OpponentSteamId.Value, data, (uint)data.Length, EP2PSend.k_EP2PSendReliable, 0);
            if (success) MainFile.Logger.Info($"[1] PvP SENDING PACKET: Sent {damage} damage.");
        }

        // --- GODOT UI BLOCKER ---
        public static void ShowWaitScreen()
        {
            if (_waitScreenOverlay != null) return;

            _waitScreenOverlay = new CanvasLayer { Layer = 100 }; // Put it above all cards

            ColorRect dimScreen = new ColorRect();
            dimScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            dimScreen.Color = new Color(0, 0, 0, 0.6f); // 60% transparent black
            dimScreen.MouseFilter = Control.MouseFilterEnum.Stop; // EATS ALL CLICKS

            Label waitText = new Label();
            waitText.Text = "Waiting for Opponent...";
            waitText.SetAnchorsPreset(Control.LayoutPreset.Center);
            waitText.AddThemeFontSizeOverride("font_size", 48); // Make it big and readable

            dimScreen.AddChild(waitText);
            _waitScreenOverlay.AddChild(dimScreen);

            if (Engine.GetMainLoop() is SceneTree tree)
            {
                tree.Root.CallDeferred(Node.MethodName.AddChild, _waitScreenOverlay);
            }
        }

        public static void HideWaitScreen()
        {
            if (_waitScreenOverlay != null)
            {
                _waitScreenOverlay.QueueFree(); // Safely deletes the node
                _waitScreenOverlay = null;
            }
        }
    }
}