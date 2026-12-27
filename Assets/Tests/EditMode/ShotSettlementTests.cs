using System;
using NUnit.Framework;
using TowerWar.Core;

public class ShotSettlementTests
{
    [Test]
    public void MovingObjects_KeepTheShotRunning()
    {
        var settlement = new ShotSettlement(1f, 10f);

        for (var i = 0; i < 9; i++)
            Assert.That(settlement.Advance(1f, true), Is.False);
    }

    [Test]
    public void ContinuousRest_CompletesTheShot()
    {
        var settlement = new ShotSettlement(1f, 10f);

        Assert.That(settlement.Advance(0.5f, true), Is.False);
        Assert.That(settlement.Advance(0.5f, false), Is.False);
        Assert.That(settlement.Advance(0.5f, false), Is.True);
        Assert.That(settlement.TimedOut, Is.False);
    }

    [Test]
    public void NewMovement_RestartsTheRestPeriod()
    {
        var settlement = new ShotSettlement(1f, 10f);
        settlement.Advance(0.5f, false);
        settlement.Advance(0.5f, true);

        Assert.That(settlement.Advance(0.5f, false), Is.False);
        Assert.That(settlement.Advance(0.5f, false), Is.True);
    }

    [Test]
    public void TimeLimit_CompletesTheShotDespiteMovement()
    {
        var settlement = new ShotSettlement(1f, 2f);

        Assert.That(settlement.Advance(1f, true), Is.False);
        Assert.That(settlement.Advance(1f, true), Is.True);
        Assert.That(settlement.TimedOut, Is.True);
    }

    [TestCase(-1f, 1f)]
    [TestCase(1f, 0f)]
    public void InvalidDurations_AreRejected(float restTime, float timeLimit)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ShotSettlement(restTime, timeLimit));
    }
}
