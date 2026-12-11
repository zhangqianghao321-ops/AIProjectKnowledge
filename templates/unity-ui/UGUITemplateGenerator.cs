using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UIAgent.Templates;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public enum UGUITemplateKind
{
    Setting,
    RewardSmall,
    RewardBig,
    TopBalance,
    AdDebug
}

public static class UGUITemplateGenerator
{
    public const string OutputDirectory = "Assets/Editor/UIAgent/Templates";

    private static readonly Color MaskColor = new Color(0f, 0f, 0f, 0.75f);
    private static readonly Color PanelColor = new Color(0.12f, 0.19f, 0.29f, 1f);
    private static readonly Color PanelLightColor = new Color(0.2f, 0.31f, 0.44f, 1f);
    private static readonly Color AccentColor = new Color(1f, 0.72f, 0.18f, 1f);
    private static readonly Color GreenColor = new Color(0.16f, 0.62f, 0.29f, 1f);
    private static readonly Color RedColor = new Color(0.78f, 0.2f, 0.2f, 1f);

    [MenuItem("Tools/UI Agent/Generate All UGUI Templates")]
    public static void GenerateAll()
    {
        EnsureOutputDirectory();
        foreach (UGUITemplateKind kind in Enum.GetValues(typeof(UGUITemplateKind)))
        {
            Generate(kind, null);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[UIAgent] Generated 5 UGUI templates in " + OutputDirectory);
    }

    public static string Generate(UGUITemplateKind kind, string outputPath)
    {
        EnsureOutputDirectory();
        if (TMP_Settings.instance == null || TMP_Settings.defaultFontAsset == null)
            throw new InvalidOperationException("Configure the default TMP font asset before generating templates.");
        var root = Build(kind);
        var path = string.IsNullOrWhiteSpace(outputPath)
            ? OutputDirectory + "/Template" + kind + ".prefab"
            : outputPath.Replace('\\', '/');

        var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        if (!string.IsNullOrEmpty(parent)) EnsureAssetFolder(parent);
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) AssetDatabase.DeleteAsset(path);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        return path;
    }

    [MenuItem("Tools/UI Agent/Validate UGUI Templates")]
    public static void ValidateAllMenu()
    {
        Debug.Log(ValidateAll());
    }

    public static string ValidateAll()
    {
        var required = new Dictionary<UGUITemplateKind, string[]>
        {
            { UGUITemplateKind.Setting, new[] { "Mask", "Panel/Title", "Panel/CloseButton", "Panel/SoundToggle", "Panel/MusicToggle", "Panel/PrivacyButton", "Panel/TermsButton" } },
            { UGUITemplateKind.RewardSmall, new[] { "InputBlocker", "ContentRoot/EffectAnchor", "ContentRoot/RewardIcon", "ContentRoot/Title", "ContentRoot/RewardAmount", "ContentRoot/CollectSource" } },
            { UGUITemplateKind.RewardBig, new[] { "Mask", "Panel/RewardIcon", "Panel/RewardAmount", "Panel/MultiplierArea", "Panel/MultiplierArea/PointerPivot", "Panel/AdClaimButton", "Panel/DirectClaimButton" } },
            { UGUITemplateKind.TopBalance, new[] { "CurrencyBar/CurrencyIcon", "CurrencyBar/BalanceText", "CurrencyBar/CashOutButton", "DiffBubble", "AddMoneyAnchor" } },
            { UGUITemplateKind.AdDebug, new[] { "Background", "Panel/Label", "Panel/InfoText", "Panel/ButtonSuccess", "Panel/ButtonFail" } }
        };

        var errors = new List<string>();
        foreach (var entry in required)
        {
            var path = OutputDirectory + "/Template" + entry.Key + ".prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                errors.Add(entry.Key + ": missing prefab");
                continue;
            }

            var canvasCount = prefab.GetComponentsInChildren<Canvas>(true).Length;
            var scalerCount = prefab.GetComponentsInChildren<CanvasScaler>(true).Length;
            var raycasterCount = prefab.GetComponentsInChildren<GraphicRaycaster>(true).Length;
            var missingCount = CountMissingScripts(prefab.transform);
            var labels = prefab.GetComponentsInChildren<TextMeshProUGUI>(true);
            if (labels.Length == 0) errors.Add(entry.Key + ": missing TMP labels");
            if (prefab.GetComponentsInChildren<Text>(true).Length != 0) errors.Add(entry.Key + ": legacy Text found");
            var badFonts = labels.Count(label => label.font == null);
            if (canvasCount != 0 || scalerCount != 0 || raycasterCount != 0)
                errors.Add(string.Format("{0}: Canvas={1}, CanvasScaler={2}, GraphicRaycaster={3}", entry.Key, canvasCount, scalerCount, raycasterCount));
            if (missingCount != 0) errors.Add(entry.Key + ": missing scripts=" + missingCount);
            if (badFonts != 0) errors.Add(entry.Key + ": missing TMP font assets=" + badFonts);
            foreach (var requiredPath in entry.Value)
            {
                if (prefab.transform.Find(requiredPath) == null) errors.Add(entry.Key + ": missing node " + requiredPath);
            }
        }

        var adPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(OutputDirectory + "/TemplateAdDebug.prefab");
        if (adPrefab != null)
        {
            var controller = adPrefab.GetComponent<AdDebugPopupTemplate>();
            if (controller == null)
            {
                errors.Add("AdDebug: missing AdDebugPopupTemplate controller");
            }
            else
            {
                var serialized = new SerializedObject(controller);
                foreach (var field in new[] { "labelText", "infoText", "successButton", "failButton", "contentPanel" })
                {
                    var property = serialized.FindProperty(field);
                    if (property == null || property.objectReferenceValue == null)
                        errors.Add("AdDebug: unbound controller field " + field);
                }
            }
        }

        return errors.Count == 0
            ? "[UIAgent] Template validation passed: prefabs=5, Canvas=0, missing=0, badFonts=0."
            : "[UIAgent] Template validation failed:\n- " + string.Join("\n- ", errors);
    }

    private static GameObject Build(UGUITemplateKind kind)
    {
        switch (kind)
        {
            case UGUITemplateKind.Setting: return BuildSetting();
            case UGUITemplateKind.RewardSmall: return BuildRewardSmall();
            case UGUITemplateKind.RewardBig: return BuildRewardBig();
            case UGUITemplateKind.TopBalance: return BuildTopBalance();
            case UGUITemplateKind.AdDebug: return BuildAdDebug();
            default: throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
        }
    }

    private static GameObject BuildSetting()
    {
        var root = CreateRoot("TemplateSetting");
        CreateButton(root.transform, "Mask", string.Empty, MaskColor, Vector2.zero, Vector2.zero, true);
        var panel = CreateImage(root.transform, "Panel", PanelColor, new Vector2(780f, 1050f), Vector2.zero, true);
        CreateText(panel.transform, "Title", "SETTINGS", 64, Color.white, new Vector2(680f, 110f), new Vector2(0f, 420f));
        CreateButton(panel.transform, "CloseButton", "X", RedColor, new Vector2(92f, 92f), new Vector2(325f, 430f));
        CreateText(panel.transform, "SoundLabel", "SOUND", 42, Color.white, new Vector2(360f, 90f), new Vector2(-150f, 220f), TextAlignmentOptions.Left);
        CreateToggle(panel.transform, "SoundToggle", true, new Vector2(170f, 82f), new Vector2(240f, 220f));
        CreateText(panel.transform, "MusicLabel", "MUSIC", 42, Color.white, new Vector2(360f, 90f), new Vector2(-150f, 60f), TextAlignmentOptions.Left);
        CreateToggle(panel.transform, "MusicToggle", true, new Vector2(170f, 82f), new Vector2(240f, 60f));
        CreateButton(panel.transform, "PrivacyButton", "PRIVACY POLICY", PanelLightColor, new Vector2(600f, 105f), new Vector2(0f, -190f));
        CreateButton(panel.transform, "TermsButton", "TERMS OF USE", PanelLightColor, new Vector2(600f, 105f), new Vector2(0f, -335f));
        CreateText(panel.transform, "Hint", "Replace visuals; keep node responsibilities and project bindings.", 25, new Color(1f, 1f, 1f, 0.65f), new Vector2(650f, 90f), new Vector2(0f, -465f));
        return root;
    }

    private static GameObject BuildRewardSmall()
    {
        var root = CreateRoot("TemplateRewardSmall");
        CreateImage(root.transform, "InputBlocker", new Color(0f, 0f, 0f, 0f), Vector2.zero, Vector2.zero, true, true);
        var content = CreateImage(root.transform, "ContentRoot", PanelColor, new Vector2(720f, 520f), Vector2.zero, true);
        CreateRect(content.transform, "EffectAnchor", new Vector2(640f, 640f), Vector2.zero);
        CreateText(content.transform, "Title", "REWARD", 58, Color.white, new Vector2(620f, 100f), new Vector2(0f, 185f));
        CreateImage(content.transform, "RewardIcon", AccentColor, new Vector2(190f, 190f), new Vector2(0f, 45f), false);
        CreateText(content.transform, "RewardAmount", "+$0.00", 56, Color.white, new Vector2(500f, 100f), new Vector2(0f, -115f));
        CreateRect(content.transform, "CollectSource", new Vector2(20f, 20f), new Vector2(0f, 45f));
        return root;
    }

    private static GameObject BuildRewardBig()
    {
        var root = CreateRoot("TemplateRewardBig");
        CreateImage(root.transform, "Mask", MaskColor, Vector2.zero, Vector2.zero, true, true);
        var panel = CreateImage(root.transform, "Panel", PanelColor, new Vector2(860f, 1240f), Vector2.zero, true);
        CreateText(panel.transform, "Title", "BIG REWARD", 62, Color.white, new Vector2(720f, 110f), new Vector2(0f, 505f));
        CreateImage(panel.transform, "RewardIcon", AccentColor, new Vector2(220f, 220f), new Vector2(0f, 315f), false);
        CreateText(panel.transform, "RewardAmount", "+$0.00", 58, Color.white, new Vector2(620f, 100f), new Vector2(0f, 155f));

        var multiplier = CreateImage(panel.transform, "MultiplierArea", PanelLightColor, new Vector2(760f, 260f), new Vector2(0f, -65f), false);
        var rates = new[] { "x2", "x3", "x5", "x3", "x2" };
        for (var i = 0; i < rates.Length; i++)
        {
            var slot = CreateImage(multiplier.transform, "Slot" + (i + 1), i == 2 ? AccentColor : new Color(0.3f, 0.43f, 0.58f, 1f), new Vector2(142f, 112f), new Vector2(-284f + i * 142f, 45f), false);
            CreateText(slot.transform, "Rate", rates[i], 38, Color.white, new Vector2(130f, 92f), Vector2.zero);
        }

        var pivot = CreateRect(multiplier.transform, "PointerPivot", new Vector2(20f, 20f), new Vector2(0f, -78f));
        CreateImage(pivot.transform, "CenterStar", AccentColor, new Vector2(60f, 60f), Vector2.zero, false);
        var pointer = CreateImage(pivot.transform, "Pointer", Color.white, new Vector2(22f, 120f), new Vector2(0f, 58f), false);
        pointer.rectTransform.pivot = new Vector2(0.5f, 0f);

        CreateButton(panel.transform, "AdClaimButton", "CLAIM MULTIPLE", GreenColor, new Vector2(620f, 125f), new Vector2(0f, -355f));
        CreateButton(panel.transform, "DirectClaimButton", "CLAIM", PanelLightColor, new Vector2(520f, 105f), new Vector2(0f, -505f));
        CreateRect(panel.transform, "CollectSource", new Vector2(20f, 20f), new Vector2(0f, 315f));
        return root;
    }

    private static GameObject BuildTopBalance()
    {
        var root = CreateRoot("TemplateTopBalance", topBar: true);
        var currencyBar = CreateImage(root.transform, "CurrencyBar", PanelColor, new Vector2(760f, 126f), new Vector2(0f, -84f), true, false, new Vector2(0.5f, 1f));
        CreateImage(currencyBar.transform, "CurrencyIcon", AccentColor, new Vector2(100f, 100f), new Vector2(-315f, 0f), false);
        CreateText(currencyBar.transform, "BalanceText", "$0.00", 46, Color.white, new Vector2(360f, 90f), new Vector2(-80f, 0f), TextAlignmentOptions.Left);
        CreateButton(currencyBar.transform, "CashOutButton", "CASH OUT", GreenColor, new Vector2(230f, 94f), new Vector2(245f, 0f));
        var bubble = CreateImage(root.transform, "DiffBubble", PanelLightColor, new Vector2(620f, 96f), new Vector2(0f, -208f), false, false, new Vector2(0.5f, 1f));
        CreateText(bubble.transform, "DiffBubbleText", "$0.00 TO CASH OUT", 30, Color.white, new Vector2(580f, 76f), Vector2.zero);
        bubble.gameObject.SetActive(false);
        CreateRect(root.transform, "AddMoneyAnchor", new Vector2(20f, 20f), new Vector2(-315f, -84f), new Vector2(0.5f, 1f));
        return root;
    }

    private static GameObject BuildAdDebug()
    {
        var root = CreateRoot("TemplateAdDebug");
        CreateImage(root.transform, "Background", new Color(0f, 0f, 0f, 0.7f), Vector2.zero, Vector2.zero, true, true);
        var panel = CreateImage(root.transform, "Panel", new Color(0.16f, 0.16f, 0.16f, 1f), new Vector2(500f, 350f), Vector2.zero, true);
        var label = CreateText(panel.transform, "Label", "Ad Debug", 42, Color.white, new Vector2(440f, 70f), new Vector2(0f, 122f));
        var info = CreateText(panel.transform, "InfoText", "Rewarded Ad\nadType: Reward\nadModule: Chest", 28, Color.white, new Vector2(430f, 145f), new Vector2(0f, 28f));
        var success = CreateButton(panel.transform, "ButtonSuccess", "SUCCESS", GreenColor, new Vector2(210f, 72f), new Vector2(-115f, -120f));
        var fail = CreateButton(panel.transform, "ButtonFail", "FAIL", RedColor, new Vector2(210f, 72f), new Vector2(115f, -120f));
        var controller = root.AddComponent<AdDebugPopupTemplate>();
        controller.Configure(label, info, success, fail, panel.rectTransform);
        return root;
    }

    private static GameObject CreateRoot(string name, bool topBar = false)
    {
        var root = new GameObject(name, typeof(RectTransform));
        var rect = root.GetComponent<RectTransform>();
        rect.localScale = Vector3.one;
        rect.anchorMin = topBar ? new Vector2(0f, 1f) : Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = topBar ? new Vector2(0.5f, 1f) : new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = topBar ? new Vector2(0f, 320f) : Vector2.zero;
        return root;
    }

    private static RectTransform CreateRect(Transform parent, string name, Vector2 size, Vector2 position, Vector2? anchor = null)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        var anchorValue = anchor ?? new Vector2(0.5f, 0.5f);
        rect.anchorMin = anchorValue;
        rect.anchorMax = anchorValue;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        rect.localScale = Vector3.one;
        return rect;
    }

    private static Image CreateImage(Transform parent, string name, Color color, Vector2 size, Vector2 position, bool raycast, bool stretch = false, Vector2? anchor = null)
    {
        var rect = CreateRect(parent, name, size, position, anchor);
        if (stretch)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = raycast;
        return image;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string value, int fontSize, Color color, Vector2 size, Vector2 position, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var rect = CreateRect(parent, name, size, position);
        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.color = color;
        text.alignment = alignment;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Truncate;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(12, fontSize / 2);
        text.fontSizeMax = fontSize;
        text.raycastTarget = false;
        return text;
    }

    private static Button CreateButton(Transform parent, string name, string label, Color color, Vector2 size, Vector2 position, bool stretch = false)
    {
        var image = CreateImage(parent, name, color, size, position, true, stretch);
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.15f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
        button.colors = colors;
        if (!string.IsNullOrEmpty(label)) CreateText(button.transform, "Label", label, 32, Color.white, size - new Vector2(20f, 12f), Vector2.zero);
        return button;
    }

    private static Toggle CreateToggle(Transform parent, string name, bool isOn, Vector2 size, Vector2 position)
    {
        var background = CreateImage(parent, name, PanelLightColor, size, position, true);
        var toggle = background.gameObject.AddComponent<Toggle>();
        var checkmark = CreateImage(background.transform, "Checkmark", GreenColor, new Vector2(size.x * 0.45f, size.y - 14f), new Vector2(size.x * 0.22f, 0f), false);
        var state = CreateText(background.transform, "StateLabel", "ON", 28, Color.white, new Vector2(size.x - 20f, size.y - 10f), Vector2.zero);
        toggle.targetGraphic = background;
        toggle.graphic = checkmark;
        toggle.isOn = isOn;
        state.raycastTarget = false;
        return toggle;
    }

    private static int CountMissingScripts(Transform root)
    {
        var count = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(root.gameObject);
        for (var i = 0; i < root.childCount; i++) count += CountMissingScripts(root.GetChild(i));
        return count;
    }

    private static void EnsureOutputDirectory()
    {
        EnsureAssetFolder(OutputDirectory);
    }

    private static void EnsureAssetFolder(string path)
    {
        var normalized = path.Replace('\\', '/').TrimEnd('/');
        if (AssetDatabase.IsValidFolder(normalized)) return;
        var parts = normalized.Split('/');
        var current = parts[0];
        for (var i = 1; i < parts.Length; i++)
        {
            var next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
