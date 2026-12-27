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
    public IEnumerator FinishedMatch_ShowsResult_AndReturnsToMenuWithoutDuplicates()
    {
        MatchSession.Configure(MatchMode.HumanVsComputer);

        yield return SceneManager.LoadSceneAsync("Level1");
        yield return null;

        Assert.That(CountBehaviours("MatchHud"), Is.EqualTo(1));
        var resultContent = GetContent("MatchResultScreen");
        Assert.That(resultContent.activeSelf, Is.False);
        Assert.That(GetContent("MatchHud").activeSelf, Is.True);

        var gameController = FindBehaviour("GameController");
        gameController.SendMessage("OnPlayerTwoDied");
        yield return null;
        yield return null;

        Assert.That(resultContent.activeSelf, Is.True);
        Assert.That(GetContent("MatchHud").activeSelf, Is.False);

        gameController.SendMessage("ReturnToMainMenu");
        yield return null;
        yield return null;

        Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("MainMenu"));
        Assert.That(CountBehaviours("PlayerInputManager"), Is.EqualTo(1));
        Assert.That(CountBehaviours("PlayerInput"), Is.Zero);
    }

    [UnityTest]
    public IEnumerator Rematch_IsBlockedBriefly_ThenStartsFreshMatchInSameMode()
    {
        MatchSession.Configure(MatchMode.HumanVsHuman);

        yield return SceneManager.LoadSceneAsync("Level1");
        yield return null;

        var finishedController = FindBehaviour("GameController");
        finishedController.SendMessage("OnPlayerOneDied");
        finishedController.SendMessage("ReloadGame");
        yield return null;
        yield return null;
        Assert.That(finishedController != null, Is.True, "The rematch must not start immediately.");

        yield return new WaitForSecondsRealtime(1f);
        finishedController.SendMessage("ReloadGame");
        yield return null;
        yield return null;

        Assert.That(finishedController == null, Is.True, "The old match must be gone.");
        Assert.That(CountBehaviours("GameController"), Is.EqualTo(1));
        Assert.That(MatchSession.Mode, Is.EqualTo(MatchMode.HumanVsHuman));
        Assert.That(GetContent("MatchResultScreen").activeSelf, Is.False);
    }

    private static GameObject GetContent(string typeName)
    {
        var behaviour = FindBehaviour(typeName);
        Assert.That(behaviour, Is.Not.Null, $"{typeName} is missing.");
        return (GameObject)behaviour.GetType().GetField("content").GetValue(behaviour);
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
