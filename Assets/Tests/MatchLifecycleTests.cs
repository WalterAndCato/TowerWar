using System.Collections;
using System.Linq;
using NUnit.Framework;
using TowerWar.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class MatchLifecycleTests
{
    [UnityTest]
    public IEnumerator SoloLevel_CreatesComputerTurnController()
    {
        MatchSession.Configure(MatchMode.HumanVsComputer);

        yield return SceneManager.LoadSceneAsync("Level1");
        yield return null;

        var gameController = FindBehaviour("GameController");
        Assert.That(gameController, Is.Not.Null);

        var hasComputerController = gameController.GetComponents<MonoBehaviour>()
            .Any(component => component && component.GetType().Name == "ComputerPlayerController");
        Assert.That(hasComputerController, Is.True,
            "A solo match must attach a ComputerPlayerController to the GameController object.");
    }

    [UnityTest]
    public IEnumerator ReloadingMainMenu_DoesNotDuplicatePlayerInputManager()
    {
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        Assert.That(CountBehaviours("PlayerInputManager"), Is.EqualTo(1));

        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;

        Assert.That(CountBehaviours("PlayerInputManager"), Is.EqualTo(1));
    }

    [UnityTest]
    public IEnumerator Shot_ChangesTurnOnlyAfterItHasSettled([Values] MatchMode mode)
    {
        yield return LoadLevel(mode);
        var gameController = FindBehaviour("GameController");
        var state = GetMatchState(gameController);

        FireWeakShot(gameController);

        Assert.That(state.Phase, Is.EqualTo(MatchPhase.ProjectileInFlight));
        Assert.That(state.CurrentPlayerIndex, Is.Zero, "The turn must not change while the shot is running.");
        Assert.That(state.CanPlayerAct(0), Is.False);
        Assert.That(state.CanPlayerAct(1), Is.False);

        yield return WaitForShotToEnd(gameController, state);

        Assert.That(state.Phase, Is.Not.EqualTo(MatchPhase.ProjectileInFlight),
            "The time limit must end every shot.");
        if (!state.IsFinished)
            Assert.That(state.CurrentPlayerIndex, Is.EqualTo(1));
    }

    [UnityTest]
    public IEnumerator CatapultLostDuringShot_FinishesMatchWithoutTurnChange(
        [Values] MatchMode mode,
        [Values(0, 1)] int loserIndex)
    {
        yield return LoadLevel(mode);
        var gameController = FindBehaviour("GameController");
        var state = GetMatchState(gameController);
        FireWeakShot(gameController);

        GameObject.Find($"Player{loserIndex + 1}").transform.position = Vector3.down * 60f;
        yield return null;
        yield return null;

        Assert.That(state.IsFinished, Is.True);
        Assert.That(state.WinnerIndex, Is.EqualTo(1 - loserIndex));

        yield return new WaitForSeconds(2f);

        Assert.That(state.IsFinished, Is.True, "A settled shot must not reopen a finished match.");
        Assert.That(state.CurrentPlayerIndex, Is.Zero);
    }

    [TearDown]
    public void ResetSession()
    {
        MatchSession.Reset();
    }

    private static IEnumerator LoadLevel(MatchMode mode)
    {
        MatchSession.Configure(mode);
        yield return SceneManager.LoadSceneAsync("Level1");
        yield return null;
    }

    private static MatchState GetMatchState(MonoBehaviour gameController)
    {
        return (MatchState)gameController.GetType().GetProperty("MatchState").GetValue(gameController);
    }

    private static void FireWeakShot(MonoBehaviour gameController)
    {
        var type = gameController.GetType();
        type.GetMethod("SelectCurrentBlock").Invoke(gameController, null);
        type.GetMethod("Fire").Invoke(gameController, new object[] { Vector2.up * 100f });
    }

    private static IEnumerator WaitForShotToEnd(MonoBehaviour gameController, MatchState state)
    {
        var timeLimit = (float)gameController.GetType().GetProperty("ShotTimeLimit").GetValue(gameController);
        var deadline = Time.time + timeLimit + 1f;
        while (state.Phase == MatchPhase.ProjectileInFlight && Time.time < deadline)
            yield return null;
    }

    private static MonoBehaviour FindBehaviour(string typeName)
    {
        return Object.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None)
            .FirstOrDefault(component => component && component.GetType().Name == typeName);
    }

    private static int CountBehaviours(string typeName)
    {
        return Object.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None)
            .Count(component => component && component.GetType().Name == typeName);
    }
}
