using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Creates the simple default UI elements used by the HUD and the result screen.</summary>
public static class MatchUiBuilder
{
    /// <summary>Adds the match UI unless the scene already contains its own version.</summary>
    public static void EnsureMatchUi(GameController gameController)
    {
        var hud = Object.FindFirstObjectByType<MatchHud>(FindObjectsInactive.Include);
        if (!hud)
        {
            hud = new GameObject("MatchHud").AddComponent<MatchHud>();
            hud.BuildDefaultLayout();
        }

        var resultScreen = Object.FindFirstObjectByType<MatchResultScreen>(FindObjectsInactive.Include);
        if (!resultScreen)
        {
            resultScreen = new GameObject("MatchResultScreen").AddComponent<MatchResultScreen>();
            resultScreen.BuildDefaultLayout();
        }

        hud.Initialize(gameController);
        resultScreen.Initialize(gameController);
    }

    public static void SetUpCanvas(GameObject root, int sortingOrder)
    {
        var canvas = GetOrAdd<Canvas>(root);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        var scaler = GetOrAdd<CanvasScaler>(root);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GetOrAdd<GraphicRaycaster>(root);
    }

    /// <summary>Anchor and pivot share one point, so offsets are measured from that screen edge.</summary>
    public static RectTransform CreateRect(
        string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    public static TMP_Text CreateText(
        string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, float fontSize)
    {
        var rect = CreateRect(name, parent, anchor, position, size);
        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    public static Image CreateImage(
        string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
    {
        var rect = CreateRect(name, parent, anchor, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static Button CreateButton(string name, Transform parent, Vector2 position, string label)
    {
        var center = new Vector2(0.5f, 0.5f);
        var size = new Vector2(440f, 80f);
        var image = CreateImage(name, parent, center, position, size, new Color(0.2f, 0.35f, 0.55f, 1f));
        image.raycastTarget = true;

        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        // The confirm key already triggers a rematch, so buttons must not react to it as well.
        button.navigation = new Navigation { mode = Navigation.Mode.None };

        CreateText("Label", image.transform, center, Vector2.zero, size, 34f).text = label;
        return button;
    }

    /// <summary>Makes a layout that was built from the context menu part of the scene to save.</summary>
    public static void MarkSceneForSaving(GameObject root)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(root.scene);
#endif
    }

    private static T GetOrAdd<T>(GameObject target) where T : Component
    {
        var component = target.GetComponent<T>();
        return component ? component : target.AddComponent<T>();
    }
}
