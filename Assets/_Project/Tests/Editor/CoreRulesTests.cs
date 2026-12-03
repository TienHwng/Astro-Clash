using NUnit.Framework;

// EditMode unit tests for the game's core rules (A02 criterion 2.5, task W-15). Run them in Unity:
// Window > General > Test Runner > EditMode > Run All. Each test names the requirement it checks.
public class CoreRulesTests {
	// ---- Match rules (FR-10, FR-15, FR-16) --------------------------------------------------------------------

	[Test]
	public void QuickMatchLength_AllowedValuesAreKept() {
		foreach (int seconds in new[] { 30, 60, 90, 120 }) Assert.AreEqual(seconds, MatchRules.ClampTime(seconds));
	}

	[Test]
	public void QuickMatchLength_UnknownValueFallsBackTo120() {
		Assert.AreEqual(120, MatchRules.ClampTime(45));
		Assert.AreEqual(120, MatchRules.ClampTime(0));
		Assert.AreEqual(120, MatchRules.ClampTime(-10));
	}

	[Test]
	public void QuickMatchLength_ChangeButtonCyclesAndWraps() {
		Assert.AreEqual(60, MatchRules.NextTime(30));
		Assert.AreEqual(90, MatchRules.NextTime(60));
		Assert.AreEqual(120, MatchRules.NextTime(90));
		Assert.AreEqual(30, MatchRules.NextTime(120));
	}

	[Test]
	public void ClassicRules_FirstToFivePilotRebuildsAfterFourSeconds() {
		Assert.AreEqual(5, MatchRules.TargetScore);
		Assert.AreEqual(4f, MatchRules.PilotRecoverySeconds);
		Assert.AreEqual(1, MatchRules.ClassicHull);
	}

	// ---- Bots (FR-21, FR-22, FR-23) ---------------------------------------------------------------------------

	[Test]
	public void BotIds_AreSeparateFromPlayerIds() {
		Assert.IsFalse(Bots.IsBot(0));
		Assert.IsFalse(Bots.IsBot(7));
		for (int i = 0; i < Bots.MaxBots; i++) Assert.IsTrue(Bots.IsBot(Bots.IdFor(i)));
	}

	[Test]
	public void BotNames_AreNumberedFromOne() {
		Assert.AreEqual("Bot 1", Bots.DisplayName(Bots.IdFor(0)));
		Assert.AreEqual("Bot 7", Bots.DisplayName(Bots.IdFor(6)));
	}

	[Test]
	public void BotLevels_HarderMeansFasterAndMoreAccurate() {
		BotProfile easy = Bots.Profile(BotLevel.Easy);
		BotProfile normal = Bots.Profile(BotLevel.Normal);
		BotProfile hard = Bots.Profile(BotLevel.Hard);

		Assert.Greater(easy.thinkInterval, normal.thinkInterval);
		Assert.Greater(normal.thinkInterval, hard.thinkInterval);
		Assert.Greater(easy.aimError, normal.aimError);
		Assert.Greater(normal.aimError, hard.aimError);
		Assert.Less(easy.leadFactor, hard.leadFactor);
		Assert.Less(easy.dashChance, hard.dashChance);
	}

	[Test]
	public void BotLevels_DodgeChanceMatchesTheSpec() {
		// Chapter 2 Table 2.28: Easy 20%, Normal 50%, Hard 85%.
		Assert.AreEqual(0.2f, Bots.Profile(BotLevel.Easy).dodgeChance, 1e-4f);
		Assert.AreEqual(0.5f, Bots.Profile(BotLevel.Normal).dodgeChance, 1e-4f);
		Assert.AreEqual(0.85f, Bots.Profile(BotLevel.Hard).dodgeChance, 1e-4f);
	}

	// ---- Scoreboard (FR-18) -----------------------------------------------------------------------------------

	[Test]
	public void Snapshot_ScoreAndNameLookUpByPlayerId() {
		var snapshot = new MatchSnapshot {
			playerIds = new ulong[] { 0, 1, Bots.IdFor(0) },
			kills = new[] { 3, 1, 2 },
			names = new[] { "KHOI", "", "" }
		};
		Assert.AreEqual(3, snapshot.ScoreOf(0));
		Assert.AreEqual(2, snapshot.ScoreOf(Bots.IdFor(0)));
		Assert.AreEqual(0, snapshot.ScoreOf(99));
		Assert.AreEqual("KHOI", snapshot.NameOf(0));
		Assert.AreEqual("Player 1", snapshot.NameOf(1));      // empty name falls back
		Assert.AreEqual("Bot 1", snapshot.NameOf(Bots.IdFor(0)));
	}

	// ---- Network (FR-24, NFR-04) ------------------------------------------------------------------------------

	[Test]
	public void LostHost_IsNoticedWithinFiveSeconds() {
		Assert.LessOrEqual(NetworkManagerGuard.DisconnectTimeoutMs, 5000);
	}
}
