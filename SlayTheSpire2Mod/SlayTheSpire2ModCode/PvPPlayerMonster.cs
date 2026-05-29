using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public sealed class PvPPlayerMonster : MonsterModel
    {
        //public override string Id => "mawler";
        protected override string VisualsPath => MegaCrit.Sts2.Core.Helpers.SceneHelper.GetScenePath("creature_visuals/mawler");
        public override int MinInitialHp => 99999;
        public override int MaxInitialHp => 99999;

        private MoveState _pvpState;
        private List<PvPAction> _actionsToExecuteThisTurn = new List<PvPAction>();
        private bool _isFirstTurn = true;

        protected override MonsterMoveStateMachine GenerateMoveStateMachine()
        {
            _pvpState = new MoveState("PVP_STATE", ExecuteTurn, new SingleAttackIntent(0));
            _pvpState.FollowUpState = _pvpState;
            return new MonsterMoveStateMachine([_pvpState], _pvpState);
        }

        private async Task ExecuteTurn(IReadOnlyList<Creature> targets)
        {
            // 1. SEND: Fire our recorded actions to the opponent
            PvPNetworkManager.SendTurnData(PvPActionRecorder.CurrentTurnQueue);
            PvPActionRecorder.Clear();

            // TURN OFF RECORDER so playback doesn't record itself!
            PvPActionRecorder.IsRecording = false;

            // 2. PLAYBACK: Execute the opponent's previous turn sequence!
            if (!_isFirstTurn && _actionsToExecuteThisTurn.Count > 0)
            {
                CombatState state = CombatManager.Instance.DebugOnlyGetState();
                Player targetPlayer = state?.Players.FirstOrDefault();

                if (targetPlayer != null)
                {
                    foreach (var action in _actionsToExecuteThisTurn)
                    {
                        if (action.Type == "Attack")
                        {
                            MainFile.Logger.Info($"Playback: Dummy Attacking for {action.Amount}");

                            // Native block/hp math perfectly bypasses Vulnerable double-dipping!
                            decimal blockedDamage = targetPlayer.Creature.DamageBlockInternal((decimal)action.Amount, (ValueProp)0);
                            decimal unblockedDamage = (decimal)action.Amount - blockedDamage;

                            if (unblockedDamage > 0m) targetPlayer.Creature.LoseHpInternal(unblockedDamage, (ValueProp)0);
                            await CreatureCmd.TriggerAnim(this.Creature, "Attack", 0.4f);
                            await Task.Delay(250); // Visual pacing
                        }
                        else if (action.Type == "SelfDamage")
                        {
                            MainFile.Logger.Info($"Playback: Dummy took {action.Amount} self-damage");
                            this.Creature.LoseHpInternal((decimal)action.Amount, (ValueProp)0);
                            await Task.Delay(250);
                        }
                        else if (action.Type == "DebuffOpponent")
                        {
                            MainFile.Logger.Info($"Playback: Dummy applying Power via ModelId to Player.");

                            // Use the exact database method you uncovered to extract and instantiate the power
                            var mutablePower = MegaCrit.Sts2.Core.Models.ModelDb.GetById<PowerModel>(action.PowerId)?.ToMutable();
                            if (mutablePower != null)
                            {
                                mutablePower.ApplyInternal(targetPlayer.Creature, (decimal)action.Amount, silent: false);
                            }

                            await Task.Delay(250);
                        }
                        else if (action.Type == "SelfBuff")
                        {
                            MainFile.Logger.Info($"Playback: Dummy applying Power via ModelId to Self.");

                            var mutablePower = MegaCrit.Sts2.Core.Models.ModelDb.GetById<PowerModel>(action.PowerId)?.ToMutable();
                            if (mutablePower != null)
                            {
                                // Apply it directly to the Dummy creature
                                mutablePower.ApplyInternal(this.Creature, (decimal)action.Amount, silent: false);
                            }

                            await Task.Delay(250);
                        }
                    }
                }
            }
            else
            {
                await Cmd.CustomScaledWait(0.2f, 0.2f);
            }

            // TURN RECORDER BACK ON for the next round
            PvPActionRecorder.IsRecording = true;

            // 3. WAIT
            if (!PvPNetworkManager.OpponentTurnReady)
            {
                PvPNetworkManager.ShowWaitScreen();
                while (!PvPNetworkManager.OpponentTurnReady) await Task.Delay(100);
                PvPNetworkManager.HideWaitScreen();
            }

            // 4. LOAD INTENT: Packet received! Load it up so the player can see what to block NEXT turn.
            PvPNetworkManager.OpponentTurnReady = false;
            _actionsToExecuteThisTurn = new List<PvPAction>(PvPNetworkManager.IncomingActionQueue);
            PvPNetworkManager.IncomingActionQueue.Clear();

            // Dynamically build a list of intents based on the opponent's exact action order!
            List<AbstractIntent> displayIntents = new List<AbstractIntent>();

            foreach (var action in _actionsToExecuteThisTurn)
            {
                if (action.Type == "Attack")
                {
                    displayIntents.Add(new SingleAttackIntent(action.Amount));
                }
                else if (action.Type == "DebuffOpponent")
                {
                    // NOTE: Verify the exact class name for Debuff Intents in StS2's code!
                    // It may be called DebuffIntent, StrongDebuffIntent, or something similar.
                    displayIntents.Add(new DebuffIntent());
                }
                else if (action.Type == "SelfBuff")
                {
                    // NOTE: Verify the exact class name for Buff Intents!
                    displayIntents.Add(new BuffIntent());
                }
                // We intentionally skip "SelfDamage" so it doesn't clutter the intent bar
            }

            // Push the entire sequence of icons to the UI!
            typeof(MoveState).GetProperty("Intents").SetValue(_pvpState, displayIntents.ToArray());
            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(this.Creature)?.RefreshIntents();

            _isFirstTurn = false;
        }
    }
}