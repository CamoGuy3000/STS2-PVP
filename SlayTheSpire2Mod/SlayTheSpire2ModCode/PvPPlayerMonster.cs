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
using System.Reflection; // REQUIRED FOR THE HACK!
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
            // We register one permanent state so the engine never crashes trying to find it!
            _pvpState = new MoveState("PVP_STATE", ExecuteTurn, new SingleAttackIntent(0));
            _pvpState.FollowUpState = _pvpState;

            return new MonsterMoveStateMachine([_pvpState], _pvpState);
        }

        private async Task ExecuteTurn(IReadOnlyList<Creature> targets)
        {
            MainFile.Logger.Info("PvP: Executing Dummy Turn!");

            // 1. EXECUTE INCOMING DAMAGE FROM THE PREVIOUS ROUND
            if (_damageToExecuteThisTurn > 0)
            {
                CombatState state = CombatManager.Instance.DebugOnlyGetState();
                Player targetPlayer = state?.Players.FirstOrDefault();

                if (targetPlayer != null)
                {
                    MainFile.Logger.Info($"PvP: Striking Player for {_damageToExecuteThisTurn}");
                    decimal blockedDamage = targetPlayer.Creature.DamageBlockInternal((decimal)_damageToExecuteThisTurn, (ValueProp)0);
                    decimal unblockedDamage = (decimal)_damageToExecuteThisTurn - blockedDamage;

                    if (unblockedDamage > 0m)
                    {
                        targetPlayer.Creature.LoseHpInternal(unblockedDamage, (ValueProp)0);
                    }
                    await CreatureCmd.TriggerAnim(this.Creature, "Attack", 0.4f);
                }
            }
            else
            {
                await Cmd.CustomScaledWait(0.2f, 0.2f);
            }

            // 2. SEND YOUR NEW DAMAGE TO THE OPPONENT
            if (PvPDamageTrackerPatch.DamageDealtThisTurn > 0)
            {
                PvPNetworkManager.SendAttack(PvPDamageTrackerPatch.DamageDealtThisTurn);
                PvPDamageTrackerPatch.DamageDealtThisTurn = 0;
            }

            // 3. PULL THEIR PACKET FOR THE NEXT ROUND
            _damageToExecuteThisTurn = PvPNetworkManager.IncomingDamageBuffer;
            PvPNetworkManager.IncomingDamageBuffer = 0;

            // 4. THE REFLECTION HACK: Bypass the private setter and inject an Array containing our Intent!
            typeof(MoveState).GetProperty("Intents").SetValue(_pvpState, new AbstractIntent[] { new SingleAttackIntent(_damageToExecuteThisTurn) });

            // Tell the UI to redraw the dagger above the dummy's head
            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(this.Creature)?.RefreshIntents();

            // Notice there is NO SetMoveImmediate here! The engine naturally loops to Turn 2!
        }

        // Called instantly by the Network Manager when a packet arrives while you are waiting
        public void UpdateIntentInstantly()
        {
            _damageToExecuteThisTurn = PvPNetworkManager.IncomingDamageBuffer;

            // Hack the property again
            typeof(MoveState).GetProperty("Intents").SetValue(_pvpState, new AbstractIntent[] { new SingleAttackIntent(_damageToExecuteThisTurn) });

            // Force the monster into the state immediately so you see it live on your screen
            this.SetMoveImmediate(_pvpState);
            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(this.Creature)?.RefreshIntents();
        }
    }
}