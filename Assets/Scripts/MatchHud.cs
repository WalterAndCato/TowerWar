using TMPro;
using TowerWar.Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows active player, phase, selected piece, angle and shot power.
/// All references are optional. Without a MatchHud in the scene, a default one is created at runtime.
/// </summary>
public class MatchHud : MonoBehaviour
{
    [Tooltip("Hidden as soon as the match has finished.")]
    public GameObject content;
    public TMP_Text turnText;
    public TMP_Text phaseText;
    public TMP_Text pieceText;
    public TMP_Text aimText;
    [Tooltip("Only visible while a human player aims.")]
    public GameObject chargeBar;
    [Tooltip("Stretched horizontally inside its parent from 0 to 100 percent.")]
    public RectTransform chargeFill;

    public Color playerOneColor = new(1f, 0.85f, 0.3f);
    public Color playerTwoColor = new(0.45f, 0.8f, 1f);

    private GameController _gameController;

    public void Initialize(GameController gameController)
    {
        _gameController = gameController;
        Refresh();
    }

    private void LateUpdate()
    {
        Refresh();
    }

    private void Refresh()
    {
        var state = _gameController ? _gameController.MatchState : null;
        var visible = state != null && !state.IsFinished;
        SetActive(content, visible);

        if (!visible)
            return;

        var playerIndex = state.CurrentPlayerIndex;
        var isComputer = MatchTexts.IsComputer(playerIndex, MatchSession.Mode);
        var input = isComputer ? null : _gameController.CurrentInput;
        var showAim = state.Phase == MatchPhase.Aiming && input;

        SetText(turnText, MatchTexts.Turn(playerIndex, MatchSession.Mode));
        if (turnText)
            turnText.color = playerIndex == 0 ? playerOneColor : playerTwoColor;

        SetText(phaseText, MatchTexts.Phase(state.Phase, isComputer, input && input.IsCharging));

        var piece = _gameController.GetCurrentPlayerAsRef().SelectedBrick;
        SetText(pieceText, piece ? $"Piece: {MatchTexts.Piece(piece.name)}" : string.Empty);

        SetText(aimText, showAim
            ? MatchTexts.Aim(input.AimRotation, playerIndex, input.Charge)
            : string.Empty);

        SetActive(chargeBar, showAim);
        if (chargeFill && showAim)
            chargeFill.anchorMax = new Vector2(input.Charge, chargeFill.anchorMax.y);
    }

    [ContextMenu("Build default layout")]
    public void BuildDefaultLayout()
    {
        if (content)
        {
            Debug.LogWarning("MatchHud already has a layout. Delete its content object first.", this);
            return;
        }

        MatchUiBuilder.SetUpCanvas(gameObject, 10);

        var top = new Vector2(0.5f, 1f);
        var panel = MatchUiBuilder.CreateImage(
            "Content", transform, top, new Vector2(0f, -20f), new Vector2(760f, 240f), new Color(0f, 0f, 0f, 0.55f));
        content = panel.gameObject;

        turnText = MatchUiBuilder.CreateText(
            "TurnText", panel.transform, top, new Vector2(0f, -12f), new Vector2(740f, 60f), 46f);
        phaseText = MatchUiBuilder.CreateText(
            "PhaseText", panel.transform, top, new Vector2(0f, -74f), new Vector2(740f, 42f), 32f);
        pieceText = MatchUiBuilder.CreateText(
            "PieceText", panel.transform, top, new Vector2(0f, -118f), new Vector2(740f, 38f), 28f);
        aimText = MatchUiBuilder.CreateText(
            "AimText", panel.transform, top, new Vector2(0f, -158f), new Vector2(740f, 38f), 28f);

        var bar = MatchUiBuilder.CreateImage(
            "ChargeBar", panel.transform, top, new Vector2(0f, -204f), new Vector2(500f, 20f),
            new Color(1f, 1f, 1f, 0.25f));
        chargeBar = bar.gameObject;

        chargeFill = MatchUiBuilder.CreateImage(
            "ChargeFill", bar.transform, Vector2.zero, Vector2.zero, Vector2.zero,
            new Color(1f, 0.45f, 0.15f, 1f)).rectTransform;
        chargeFill.anchorMax = new Vector2(0f, 1f);
        MatchUiBuilder.MarkSceneForSaving(gameObject);
    }

    private static void SetText(TMP_Text target, string value)
    {
        if (target)
            target.text = value;
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target && target.activeSelf != active)
            target.SetActive(active);
    }
}
