using NUnit.Framework;
using TowerWar.Core;

public class MatchTextsTests
{
    [TestCase(0, MatchMode.HumanVsComputer, "Player 1's turn")]
    [TestCase(1, MatchMode.HumanVsComputer, "Computer's turn")]
    [TestCase(1, MatchMode.HumanVsHuman, "Player 2's turn")]
    public void Turn_NamesActivePlayer(int playerIndex, MatchMode mode, string expected)
    {
        Assert.That(MatchTexts.Turn(playerIndex, mode), Is.EqualTo(expected));
    }

    [Test]
    public void Phase_EveryPhaseHasText()
    {
        foreach (MatchPhase phase in System.Enum.GetValues(typeof(MatchPhase)))
        {
            Assert.That(MatchTexts.Phase(phase, false, false), Is.Not.Empty, phase.ToString());
            Assert.That(MatchTexts.Phase(phase, true, false), Is.Not.Empty, phase.ToString());
        }
    }

    [Test]
    public void Phase_ChargingDiffersFromAiming()
    {
        Assert.That(MatchTexts.Phase(MatchPhase.Aiming, false, true),
            Is.Not.EqualTo(MatchTexts.Phase(MatchPhase.Aiming, false, false)));
    }

    [TestCase(0f, 0, 0)]
    [TestCase(45f, 0, 45)]
    [TestCase(-30f, 0, -30)]
    [TestCase(180f, 1, 0)]
    [TestCase(135f, 1, 45)]
    [TestCase(210f, 1, -30)]
    [TestCase(405f, 0, 45)]
    [TestCase(-225f, 1, 45)]
    public void Elevation_IsMeasuredTowardsOpponent(float rotation, int playerIndex, int expected)
    {
        Assert.That(MatchTexts.Elevation(rotation, playerIndex), Is.EqualTo(expected));
    }

    [TestCase("BlockWood-0001", "Wood block")]
    [TestCase("BlockStone-0003 (12)", "Stone block")]
    [TestCase("WoodBeam 4m(Clone)", "Wood beam 4m")]
    [TestCase("Boulder 1.5x1.5 (2)", "Boulder 1.5x1.5")]
    [TestCase("", "")]
    public void Piece_ProducesReadableLabel(string objectName, string expected)
    {
        Assert.That(MatchTexts.Piece(objectName), Is.EqualTo(expected));
    }

    [Test]
    public void Result_NamesWinnerAndLoser()
    {
        Assert.That(MatchTexts.Winner(0, MatchMode.HumanVsComputer), Is.EqualTo("Player 1 wins!"));
        Assert.That(MatchTexts.Loser(0, MatchMode.HumanVsComputer), Is.EqualTo("Computer loses"));
        Assert.That(MatchTexts.Winner(1, MatchMode.HumanVsHuman), Is.EqualTo("Player 2 wins!"));
        Assert.That(MatchTexts.Loser(1, MatchMode.HumanVsHuman), Is.EqualTo("Player 1 loses"));
    }
}
