using NUnit.Framework;

namespace HouseOfSecret.Tests
{
    public class GameStateTests
    {
        [Test]
        public void ModifyComposure_DecreasesAndClampsBetween0And100()
        {
            var state = new GameStateLogic();
            state.ResetAll(PlayerRoute.Nora);

            int delta = state.ModifyComposure(-25);
            Assert.AreEqual(-25, delta);
            Assert.AreEqual(75, state.ComposureScore);

            state.ModifyComposure(-200);
            Assert.AreEqual(0, state.ComposureScore);

            state.ModifyComposure(500);
            Assert.AreEqual(100, state.ComposureScore);
        }

        [Test]
        public void ModifyComposure_JohanCharmAppliesExtraMinus5OnEmpathy()
        {
            var state = new GameStateLogic();
            state.ResetAll(PlayerRoute.Johan);

            int delta = state.ModifyComposure(-10, isEmpathy: true);
            Assert.AreEqual(-15, delta);
            Assert.AreEqual(85, state.ComposureScore);

            // Non-empathy choice on Johan should not get Charm bonus
            int normalDelta = state.ModifyComposure(-10, isEmpathy: false);
            Assert.AreEqual(-10, normalDelta);
            Assert.AreEqual(75, state.ComposureScore);
        }

        [Test]
        public void AddClue_PreventsDuplicates()
        {
            var state = new GameStateLogic();
            state.ResetAll(PlayerRoute.Johan);

            Assert.IsTrue(state.AddClue(GameStateLogic.ClueMirrorAngle));
            Assert.IsFalse(state.AddClue(GameStateLogic.ClueMirrorAngle));
            Assert.AreEqual(1, state.CollectedClues.Count);
            Assert.IsTrue(state.HasClue(GameStateLogic.ClueMirrorAngle));
        }

        [Test]
        public void CheckAndUnlockSlip_TriggersOnTurn4Or5WhenComposureAtMost50()
        {
            var state = new GameStateLogic();
            state.ResetAll(PlayerRoute.Johan);

            // Turn 1, composure 40 -> should NOT unlock yet
            state.ModifyComposure(-60);
            Assert.IsFalse(state.CheckAndUnlockSlip());

            // Advance to Turn 4 (consume 3 turns: 6 -> 5 -> 4 -> 3 remaining => turn 4)
            state.ConsumeTurn();
            state.ConsumeTurn();
            state.ConsumeTurn();
            Assert.AreEqual(4, state.CurrentTurnNumber);

            Assert.IsTrue(state.CheckAndUnlockSlip());
            Assert.IsTrue(state.IsSlipUnlocked);
            Assert.IsTrue(state.HasClue(GameStateLogic.ClueBalconyKey));
        }

        [Test]
        public void EvaluateEnding_MatchesPrdConditions()
        {
            // Case 1: True Ending with Clue_BalconyKey & composure <= 30
            var state = new GameStateLogic();
            state.ResetAll(PlayerRoute.Johan);
            state.AddClue(GameStateLogic.ClueBalconyKey);
            state.ModifyComposure(-70); // 30
            state.SubmitClue(GameStateLogic.ClueBalconyKey);
            Assert.AreEqual(EndingType.TrueEnding, state.EvaluateEnding());

            // Case 2: True Ending fallback with Clue_MirrorAngle when Clue_BalconyKey not unlocked
            state.ResetAll(PlayerRoute.Johan);
            state.AddClue(GameStateLogic.ClueMirrorAngle);
            state.ModifyComposure(-75); // 25
            state.SubmitClue(GameStateLogic.ClueMirrorAngle);
            Assert.AreEqual(EndingType.TrueEnding, state.EvaluateEnding());

            // Case 3: Bad Ending when composure > 30
            state.ResetAll(PlayerRoute.Johan);
            state.AddClue(GameStateLogic.ClueBalconyKey);
            state.ModifyComposure(-69); // 31
            state.SubmitClue(GameStateLogic.ClueBalconyKey);
            Assert.AreEqual(EndingType.BadEnding, state.EvaluateEnding());

            // Case 4: Bad Ending when wrong clue (Clue_LedgerPage) submitted
            state.ResetAll(PlayerRoute.Johan);
            state.AddClue(GameStateLogic.ClueLedgerPage);
            state.ModifyComposure(-80); // 20
            state.SubmitClue(GameStateLogic.ClueLedgerPage);
            Assert.AreEqual(EndingType.BadEnding, state.EvaluateEnding());
        }
    }
}
