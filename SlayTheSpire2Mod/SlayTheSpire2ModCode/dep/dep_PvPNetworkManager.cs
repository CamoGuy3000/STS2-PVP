//using MegaCrit.Sts2.Core.Combat;
//using MegaCrit.Sts2.Core.Commands;
//using MegaCrit.Sts2.Core.Entities.Creatures;
//using MegaCrit.Sts2.Core.Entities.Multiplayer; // For NetClientData
//using MegaCrit.Sts2.Core.MonsterMoves.Intents;
//using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
//using System.Linq;
//using System.Threading.Tasks;

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    public static class PvPNetworkManager
//    {
//        public static void Initialize()
//        {
//            // Tell Slay the Spire 2's networking engine to route these specific packets to our custom method!
//            MegaCrit.Sts2.Core.Runs.RunManager.Instance.NetService.RegisterMessageHandler<PvPAttackMessage>(OnAttackReceived);
//        }

//        // This method automatically runs the moment a PvPAttackMessage arrives from the internet
//        private static void OnAttackReceived(PvPAttackMessage message, ulong senderId)
//        {
//            MainFile.Logger.Info($"NETWORK: Received attack for {message.Damage} damage from SteamID: {senderId}!");

//            CombatState state = CombatManager.Instance.DebugOnlyGetState();
//            if (state == null) return;

//            Creature opponentCreature = state.Enemies.FirstOrDefault();
//            if (opponentCreature == null || opponentCreature.Monster == null) return;

//            // Same exact logic from our local simulation! 
//            MoveState waitState = new MoveState("WAITING",
//                async (t) => await Cmd.CustomScaledWait(0.5f, 0.5f),
//                new SingleAttackIntent(0));
//            waitState.FollowUpState = waitState;

//            MoveState networkedMove = new MoveState("NETWORK_ATTACK",
//                async (targets) =>
//                {
//                    await DamageCmd.Attack(message.Damage)
//                        .FromMonster(opponentCreature.Monster)
//                        .WithAttackerAnim("Attack", 0.2f)
//                        .Execute(null);
//                },
//                new SingleAttackIntent(message.Damage));

//            networkedMove.FollowUpState = waitState;

//            // Inject the internet damage into the dummy!
//            opponentCreature.Monster.SetMoveImmediate(networkedMove);
//            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(opponentCreature)?.RefreshIntents();
//        }
//    }
//}