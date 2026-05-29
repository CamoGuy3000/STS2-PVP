using System;
using System.Linq;
using HarmonyLib;
using Steamworks;
using Godot;
using MegaCrit.Sts2.Core.Combat;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    [HarmonyPatch("MegaCrit.Sts2.Core.Multiplayer.NetSingleplayerGameService", "Update")]
    public static class PvPNetworkManager
    {
        public static CSteamID? OpponentSteamId;

        public static int LocalPlayerRole = 1;
        public static List<PvPAction> IncomingActionQueue = new List<PvPAction>();
        public static bool OpponentTurnReady = false;
        public static bool IsWaitingForOpponent = false;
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
                    if (remoteId == OpponentSteamId.Value && size > 4)
                    {
                        PvPPacket packet = PvPPacket.Deserialize(buffer);

                        // Lock in the opponent's entire action queue!
                        IncomingActionQueue = packet.Actions;
                        OpponentTurnReady = true;

                        MainFile.Logger.Info($"[3] PvP UNPACKED: Opponent locked in {packet.Actions.Count} actions.");
                    }
                }
            }
        }

        public static void SendTurnData(List<PvPAction> actions)
        {
            if (!OpponentSteamId.HasValue) return;

            PvPPacket payload = new PvPPacket { SenderRole = LocalPlayerRole, Actions = actions };
            byte[] data = payload.Serialize();

            bool success = SteamNetworking.SendP2PPacket(OpponentSteamId.Value, data, (uint)data.Length, EP2PSend.k_EP2PSendReliable, 0);
            if (success) MainFile.Logger.Info($"[1] PvP SENDING PACKET: Sent {actions.Count} actions.");
        }

        // --- GODOT UI BLOCKER ---
        public static void ShowWaitScreen()
        {
            IsWaitingForOpponent = true; // Lock card playing

            if (_waitScreenOverlay != null) return;

            _waitScreenOverlay = new CanvasLayer { Layer = 100 };

            ColorRect dimScreen = new ColorRect();
            dimScreen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            dimScreen.Color = new Color(0, 0, 0, 0.6f);
            dimScreen.MouseFilter = Control.MouseFilterEnum.Stop;

            Label waitText = new Label();
            waitText.Text = "Waiting for Opponent...";
            waitText.SetAnchorsPreset(Control.LayoutPreset.Center);
            waitText.AddThemeFontSizeOverride("font_size", 48);

            dimScreen.AddChild(waitText);
            _waitScreenOverlay.AddChild(dimScreen);

            if (Engine.GetMainLoop() is SceneTree tree)
            {
                // ADD SYNCHRONOUSLY: Fixes the Windows p_child null error
                tree.Root.AddChild(_waitScreenOverlay);
            }
        }

        public static void HideWaitScreen()
        {
            IsWaitingForOpponent = false; // Unlock card playing

            // THREAD SAFE DELETION: Fixes the Mac/Metal hard lockup
            if (_waitScreenOverlay != null && Godot.GodotObject.IsInstanceValid(_waitScreenOverlay))
            {
                _waitScreenOverlay.CallDeferred(Godot.Node.MethodName.QueueFree);
                _waitScreenOverlay = null;
            }
        }
    }
}