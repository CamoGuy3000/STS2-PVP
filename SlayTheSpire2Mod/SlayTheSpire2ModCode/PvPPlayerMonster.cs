using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public sealed class PvPPlayerMonster : MonsterModel
    {
        protected override string VisualsPath => SceneHelper.GetScenePath("creature_visuals/mawler");
        public override int MinInitialHp => 99999;
        public override int MaxInitialHp => 99999;

        private MoveState _pvpState;
        private int _damageToExecuteThisTurn = 0;

        protected override MonsterMoveStateMachine GenerateMoveStateMachine()
        {
            _pvpState = new MoveState("PVP_STATE", ExecuteTurn, new SingleAttackIntent(0));
            _pvpState.FollowUpState = _pvpState;
            return new MonsterMoveStateMachine([_pvpState], _pvpState);
        }

        private async Task ExecuteTurn(IReadOnlyList<Creature> targets)
        {
            MainFile.Logger.Info("PvP: Player ended turn. Executing sequence...");

            // 1. SEND: Fire our newly tallied damage to the opponent
            PvPNetworkManager.SendAttack(PvPDamageTrackerPatch.DamageDealtThisTurn);
            PvPDamageTrackerPatch.DamageDealtThisTurn = 0;

            // 2. RESOLVE: The opponent's attack hits us! (Based on the intent they showed us)
            if (_damageToExecuteThisTurn > 0)
            {
                CombatState state = CombatManager.Instance.DebugOnlyGetState();
                Player targetPlayer = state?.Players.FirstOrDefault();
                if (targetPlayer != null)
                {
                    MainFile.Logger.Info($"PvP: Resolving {_damageToExecuteThisTurn} incoming damage.");
                    decimal blockedDamage = targetPlayer.Creature.DamageBlockInternal((decimal)_damageToExecuteThisTurn, (ValueProp)0);
                    decimal unblockedDamage = (decimal)_damageToExecuteThisTurn - blockedDamage;

                    if (unblockedDamage > 0m) targetPlayer.Creature.LoseHpInternal(unblockedDamage, (ValueProp)0);
                    await CreatureCmd.TriggerAnim(this.Creature, "Attack", 0.4f);
                }
            }
            else
            {
                await Cmd.CustomScaledWait(0.2f, 0.2f);
            }

            // 3. WAIT: Put up the UI Blocker and pause the engine until their next packet arrives
            MainFile.Logger.Info("PvP: Lockstep - Waiting for opponent's next turn packet...");
            PvPNetworkManager.ShowWaitScreen();

            while (!PvPNetworkManager.OpponentTurnReady)
            {
                await Task.Delay(100);
            }

            // 4. UPDATE INTENT: Packet received! Load it up for our next turn.
            PvPNetworkManager.OpponentTurnReady = false;
            _damageToExecuteThisTurn = PvPNetworkManager.IncomingDamageBuffer;
            PvPNetworkManager.IncomingDamageBuffer = 0;

            // Update the UI so the player can see what they need to block!
            typeof(MoveState).GetProperty("Intents").SetValue(_pvpState, new AbstractIntent[] { new SingleAttackIntent(_damageToExecuteThisTurn) });
            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(this.Creature)?.RefreshIntents();
        }

        public void UpdateIntentInstantly()
        {
            _damageToExecuteThisTurn = PvPNetworkManager.IncomingDamageBuffer;
            typeof(MoveState).GetProperty("Intents").SetValue(_pvpState, new AbstractIntent[] { new SingleAttackIntent(_damageToExecuteThisTurn) });
            this.SetMoveImmediate(_pvpState);
            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(this.Creature)?.RefreshIntents();
        }
    }
}