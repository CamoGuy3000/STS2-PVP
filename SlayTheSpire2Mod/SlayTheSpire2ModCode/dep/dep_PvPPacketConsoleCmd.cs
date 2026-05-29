//using MegaCrit.Sts2.Core.Combat;
//using MegaCrit.Sts2.Core.Commands;
//using MegaCrit.Sts2.Core.DevConsole;
//using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
//using MegaCrit.Sts2.Core.Entities.Creatures;
//using MegaCrit.Sts2.Core.Entities.Players;
//using MegaCrit.Sts2.Core.MonsterMoves.Intents;
//using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    public class PvPPacketConsoleCmd : AbstractConsoleCmd
//    {
//        public override string CmdName => "pvp_sim";
//        public override string Args => "<damage:int>";
//        public override string Description => "Simulates receiving an attack packet from the opponent.";
//        public override bool IsNetworked => false;

//        public override CmdResult Process(Player? issuingPlayer, string[] args)
//        {
//            if (!CombatManager.Instance.IsInProgress || args.Length == 0) return new CmdResult(success: false, "Must be in combat and provide a damage number.");

//            int incomingDamage = int.Parse(args[0]);

//            CombatState state = CombatManager.Instance.DebugOnlyGetState();
//            Creature opponentCreature = state.Enemies.FirstOrDefault();
//            if (opponentCreature == null || opponentCreature.Monster == null) return new CmdResult(success: false, "Could not find the opponent!");

//            // 1. Create the waiting state we want to fall back to
//            MoveState waitState = new MoveState("WAITING",
//                async (t) => await Cmd.CustomScaledWait(0.5f, 0.5f),
//                new SingleAttackIntent(0));
//            waitState.FollowUpState = waitState;

//            // 2. Create the simulated network attack
//            MoveState networkedMove = new MoveState("NETWORK_ATTACK",
//                async (targets) =>
//                {
//                    await DamageCmd.Attack(incomingDamage)
//                        .FromMonster(opponentCreature.Monster)
//                        .WithAttackerAnim("Attack", 0.2f)
//                        .Execute(null);
//                },
//                new SingleAttackIntent(incomingDamage));

//            // 3. Safely link them! Instead of force-swapping mid-turn, tell the state machine what to do NEXT.
//            networkedMove.FollowUpState = waitState;

//            // 4. Inject it into the dummy
//            opponentCreature.Monster.SetMoveImmediate(networkedMove);
//            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(opponentCreature)?.RefreshIntents();

//            return new CmdResult(success: true, "Simulated Attack Queued!");
//        }
//    }
//}