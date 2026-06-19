using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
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
        //protected override string VisualsPath => SceneHelper.GetScenePath("creature_visuals/mawler");
        protected override string VisualsPath => SceneHelper.GetScenePath($"creature_visuals/{PvPNetworkManager.OpponentCharacterClass}");
        public override int MinInitialHp => 99999;
        public override int MaxInitialHp => 99999;

        private MoveState _pvpState;
        private List<PvPAction> _actionsToExecuteThisTurn = new List<PvPAction>();
        private bool _isFirstTurn = true;

        protected override MonsterMoveStateMachine GenerateMoveStateMachine()
        {
            MainFile.Logger.Info($"[PvPMonster] I spawned and I should have {VisualsPath} visuals \n\tFrom network manager: {PvPNetworkManager.OpponentCharacterClass}");

            FlipSpriteAsync();

            _pvpState = new MoveState("PVP_STATE", ExecuteTurn, new SingleAttackIntent(0));
            _pvpState.FollowUpState = _pvpState;
            return new MonsterMoveStateMachine([_pvpState], _pvpState);
        }

        private async void FlipSpriteAsync()
        {
            // Wait for the engine to link the Logic to the Creature
            while (this.Creature == null) await Task.Delay(50);

            // Wait for the visual Body node to physically load into the room
            Godot.Node2D bodyNode = null;
            while (bodyNode == null)
            {
                bodyNode = MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(this.Creature)?.Body;
                if (bodyNode == null) await Task.Delay(50);
            }

            // Player models natively face Right (Positive X).
            // We force the X scale to be negative so they face Left towards you!
            var currentScale = bodyNode.Scale;
            bodyNode.Scale = new Godot.Vector2(-System.Math.Abs(currentScale.X), currentScale.Y);

            MainFile.Logger.Info("PvP: Flipped the Dummy to face the player!");
        }

        private async Task ExecuteTurn(IReadOnlyList<Creature> targets)
        {
            CombatState state = CombatManager.Instance.DebugOnlyGetState();
            Player targetPlayer = state?.Players.FirstOrDefault();

            // 1. Turn off recording FIRST so we don't accidentally record the dummy
            PvPActionRecorder.IsRecording = false;

            // 2. PLAYBACK: The Dummy executes the opponent's previous turn against you
            if (!_isFirstTurn && _actionsToExecuteThisTurn.Count > 0)
            {
                if (targetPlayer != null)
                {
                    foreach (var action in _actionsToExecuteThisTurn)
                    {
                        if (action.Type == "Attack")
                        {
                            MainFile.Logger.Info($"Playback: Dummy executing {action.Amount} Post-Math Damage");
                            decimal blockedDamage = targetPlayer.Creature.DamageBlockInternal((decimal)action.Amount, (ValueProp)0);
                            decimal unblockedDamage = (decimal)action.Amount - blockedDamage;

                            if (unblockedDamage > 0m) targetPlayer.Creature.LoseHpInternal(unblockedDamage, (ValueProp)0);

                            await CreatureCmd.TriggerAnim(this.Creature, "Attack", 0.4f);
                            await Task.Delay(250);
                        }
                        else if (action.Type == "SelfDamage")
                        {
                            targetPlayer.Creature.LoseHpInternal((decimal)action.Amount, (ValueProp)0);
                            await Task.Delay(250);
                        }
                        else if (action.Type == "DebuffOpponent")
                        {
                            SafeApplyPower(targetPlayer.Creature, action.PowerId, action.Amount);
                            await Task.Delay(250);
                        }
                        else if (action.Type == "SelfBuff")
                        {
                            SafeApplyPower(this.Creature, action.PowerId, action.Amount);
                            await Task.Delay(250);
                        }
                    }
                }
            }
            else
            {
                await Cmd.CustomScaledWait(0.2f, 0.2f);
            }

            // 3. CAPTURE TRUE HP: We grab your health AFTER the Dummy is done hitting you!
            int myHp = targetPlayer != null ? (int)targetPlayer.Creature.CurrentHp : 80;
            int myMaxHp = targetPlayer != null ? (int)targetPlayer.Creature.MaxHp : 80;

            // 4. SEND THE PACKET: Send your recorded actions + your final, post-damage HP
            PvPNetworkManager.SendTurnData(PvPActionRecorder.CurrentTurnQueue, myHp, myMaxHp);

            // 5. CLEANUP: Reset the recorder for your upcoming turn
            PvPActionRecorder.Clear();
            PvPActionRecorder.IsRecording = true;

            // 6. WAIT FOR OPPONENT
            if (!PvPNetworkManager.OpponentTurnReady)
            {
                PvPNetworkManager.ShowWaitScreen();
                while (!PvPNetworkManager.OpponentTurnReady) await Task.Delay(100);
                PvPNetworkManager.HideWaitScreen();
            }

            PvPNetworkManager.OpponentTurnReady = false;
            _actionsToExecuteThisTurn = new List<PvPAction>(PvPNetworkManager.IncomingActionQueue);
            PvPNetworkManager.IncomingActionQueue.Clear();

            // 7. SYNC OPPONENT HP
            if (PvPNetworkManager.IncomingTrueMaxHp > 0)
            {
                this.Creature.SetMaxHpInternal(PvPNetworkManager.IncomingTrueMaxHp);
                this.Creature.SetCurrentHpInternal(PvPNetworkManager.IncomingTrueHp);
            }

            // 8. GENERATE INTENTS
            List<AbstractIntent> displayIntents = new List<AbstractIntent>();
            foreach (var action in _actionsToExecuteThisTurn)
            {
                if (action.Type == "Attack") displayIntents.Add(new SingleAttackIntent(action.Amount));
                else if (action.Type == "DebuffOpponent") displayIntents.Add(new DebuffIntent());
                else if (action.Type == "SelfBuff") displayIntents.Add(new BuffIntent());
            }

            if (displayIntents.Count == 0) displayIntents.Add(new SingleAttackIntent(0));

            typeof(MoveState).GetProperty("Intents").SetValue(_pvpState, displayIntents.ToArray());
            MegaCrit.Sts2.Core.Nodes.Rooms.NCombatRoom.Instance?.GetCreatureNode(this.Creature)?.RefreshIntents();

            _isFirstTurn = false;
        }

        // CRASH FIX: Safely handles both Instanced and Non-Instanced powers natively
        private void SafeApplyPower(Creature target, ModelId powerId, int amount)
        {
            var existingPower = target.Powers.FirstOrDefault(p => p.Id == powerId);
            if (existingPower != null)
            {
                existingPower.SetAmount(existingPower.Amount + amount, silent: false);
            }
            else
            {
                var mutablePower = MegaCrit.Sts2.Core.Models.ModelDb.GetById<PowerModel>(powerId)?.ToMutable();
                if (mutablePower != null) mutablePower.ApplyInternal(target, (decimal)amount, silent: false);
            }
        }


    }
}