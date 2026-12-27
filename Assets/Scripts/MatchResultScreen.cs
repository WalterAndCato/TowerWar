using TMPro;
using TowerWar.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Shows the loser and offers rematch and main menu once the match has finished.
/// The winner is shown by GameController.winText.
/// </summary>
public class MatchResultScreen : MonoBehaviour
{
    [Tooltip("Hidden until the match has finished. Must not be the object that carries this component.")]
    public GameObject content;
    public TMP_Text loserText;
    public Button rematchButton;
    public Button mainMenuButton;

    private GameController _gameController;

    public void Initialize(GameController gameController)
    {
        _gameController = gameController;

        if (rematchButton)
            rematchButton.onClick.AddListener(_gameController.ReloadGame);
        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(_gameController.ReturnToMainMenu);

        if (content)
            content.SetActive(false);
    }

    private void Update()
    {
        var state = _gameController ? _gameController.MatchState : null;
        if (state?.WinnerIndex == null)
            return;

        if (content && !content.activeSelf)
        {
            if (loserText)
                loserText.text = MatchTexts.Loser(state.WinnerIndex.Value, MatchSession.Mode);

            content.SetActive(true);
        }

        if (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
            _gameController.ReturnToMainMenu();
    }

    [ContextMenu("Build default layout")]
    public void BuildDefaultLayout()
    {
        if (content)
        {
            Debug.LogWarning("MatchResultScreen already has a layout. Delete its content object first.", this);
            return;
        }

        MatchUiBuilder.SetUpCanvas(gameObject, 20);

        var center = new Vector2(0.5f, 0.5f);
        var panel = MatchUiBuilder.CreateImage(
            "Content", transform, center, new Vector2(0f, -100f), new Vector2(620f, 320f),
            new Color(0f, 0f, 0f, 0.65f));
        content = panel.gameObject;

        loserText = MatchUiBuilder.CreateText(
            "LoserText", panel.transform, center, new Vector2(0f, 105f), new Vector2(600f, 60f), 44f);
        rematchButton = MatchUiBuilder.CreateButton(
            "RematchButton", panel.transform, new Vector2(0f, 15f), "Rematch (Space / A)");
        mainMenuButton = MatchUiBuilder.CreateButton(
            "MainMenuButton", panel.transform, new Vector2(0f, -85f), "Main menu (Esc / B)");
        MatchUiBuilder.MarkSceneForSaving(gameObject);
    }
}
