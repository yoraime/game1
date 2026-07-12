using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Game.Core;
using Game.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Procedurally builds Assets/Scenes/Boot.unity: the full UI hierarchy the
    /// controllers expect, wired up via SerializedObject instead of hand-clicking
    /// dozens of Inspector references. Rerun via Tools > Build Boot Scene any time
    /// the hierarchy needs to be regenerated (e.g. after adding new controller fields).
    /// </summary>
    public static class SceneBuilder
    {
        private const float ReferenceWidth = 1080f;
        private const float ReferenceHeight = 1920f;

        [MenuItem("Tools/Build Boot Scene")]
        public static void BuildBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraGO.tag = "MainCamera";
            var camera = cameraGO.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.08f, 0.12f);

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.matchWidthOrHeight = 0.5f;

            var mainMenu = BuildMainMenuPanel(canvasGO.transform);
            var campaignMap = BuildCampaignMapPanel(canvasGO.transform);
            var battleScreen = BuildBattleScreenPanel(canvasGO.transform);
            var summonScreen = BuildSummonScreenPanel(canvasGO.transform);

            var bootstrapGO = new GameObject("GameBootstrap");
            var bootstrap = bootstrapGO.AddComponent<GameBootstrap>();
            BindField(bootstrap, "mainMenu", mainMenu);
            BindField(bootstrap, "campaignMap", campaignMap);
            BindField(bootstrap, "battleScreen", battleScreen);
            BindField(bootstrap, "summonScreen", summonScreen);

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            const string scenePath = "Assets/Scenes/Boot.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

            Debug.Log("SceneBuilder: Boot scene built at " + scenePath);
        }

        private static MainMenuController BuildMainMenuPanel(Transform canvasTransform)
        {
            var panel = CreatePanel("MainMenuPanel", canvasTransform, new Color(0.15f, 0.15f, 0.22f, 0.95f));
            var gold = CreateText(panel.transform, "GoldText", "Gold: 0", 36);
            var campaignButton = CreateButton(panel.transform, "CampaignButton", "Campaign");
            var summonButton = CreateButton(panel.transform, "SummonButton", "Summon");

            var rosterGO = CreatePanel("RosterPanel", panel.transform, new Color(0.2f, 0.2f, 0.28f, 0.95f), startInactive: false);
            rosterGO.GetComponent<LayoutElement>().preferredHeight = 640;

            var heroName = CreateText(rosterGO.transform, "HeroNameText", "Hero", 30);
            var heroStats = CreateText(rosterGO.transform, "HeroStatsText", "Stats", 24);
            var nextHero = CreateButton(rosterGO.transform, "NextHeroButton", "Next Hero");
            var prevHero = CreateButton(rosterGO.transform, "PrevHeroButton", "Prev Hero");
            var cycleWeapon = CreateButton(rosterGO.transform, "CycleWeaponButton", "Cycle Weapon");
            var cycleArmor = CreateButton(rosterGO.transform, "CycleArmorButton", "Cycle Armor");
            var cycleAccessory = CreateButton(rosterGO.transform, "CycleAccessoryButton", "Cycle Accessory");

            var roster = rosterGO.AddComponent<RosterPanelController>();
            BindField(roster, "heroNameText", heroName);
            BindField(roster, "heroStatsText", heroStats);
            BindField(roster, "nextHeroButton", nextHero);
            BindField(roster, "prevHeroButton", prevHero);
            BindField(roster, "cycleWeaponButton", cycleWeapon);
            BindField(roster, "cycleArmorButton", cycleArmor);
            BindField(roster, "cycleAccessoryButton", cycleAccessory);

            var controller = panel.AddComponent<MainMenuController>();
            BindField(controller, "root", panel);
            BindField(controller, "campaignButton", campaignButton);
            BindField(controller, "summonButton", summonButton);
            BindField(controller, "goldText", gold);
            BindField(controller, "rosterPanel", roster);

            return controller;
        }

        private static CampaignMapController BuildCampaignMapPanel(Transform canvasTransform)
        {
            var panel = CreatePanel("CampaignMapPanel", canvasTransform, new Color(0.15f, 0.2f, 0.15f, 0.95f));
            var stageName = CreateText(panel.transform, "StageNameText", "Stage", 32);
            var stageInfo = CreateText(panel.transform, "StageInfoText", "Info", 24);
            var next = CreateButton(panel.transform, "NextStageButton", "Next Stage");
            var prev = CreateButton(panel.transform, "PrevStageButton", "Prev Stage");
            var enter = CreateButton(panel.transform, "EnterBattleButton", "Enter Battle");
            var back = CreateButton(panel.transform, "BackButton", "Back");

            var controller = panel.AddComponent<CampaignMapController>();
            BindField(controller, "root", panel);
            BindField(controller, "stageNameText", stageName);
            BindField(controller, "stageInfoText", stageInfo);
            BindField(controller, "nextStageButton", next);
            BindField(controller, "prevStageButton", prev);
            BindField(controller, "enterBattleButton", enter);
            BindField(controller, "backButton", back);

            return controller;
        }

        private static BattleScreenController BuildBattleScreenPanel(Transform canvasTransform)
        {
            var panel = CreatePanel("BattleScreenPanel", canvasTransform, new Color(0.22f, 0.15f, 0.15f, 0.95f));
            var stageName = CreateText(panel.transform, "StageNameText", "Stage", 32);

            var log = CreateText(panel.transform, "LogText", string.Empty, 20);
            log.alignment = TextAlignmentOptions.TopLeft;
            log.GetComponent<LayoutElement>().preferredHeight = 700;

            var result = CreateText(panel.transform, "ResultText", string.Empty, 40);
            var continueButton = CreateButton(panel.transform, "ContinueButton", "Continue");

            var controller = panel.AddComponent<BattleScreenController>();
            BindField(controller, "root", panel);
            BindField(controller, "stageNameText", stageName);
            BindField(controller, "logText", log);
            BindField(controller, "resultText", result);
            BindField(controller, "continueButton", continueButton);

            return controller;
        }

        private static SummonScreenController BuildSummonScreenPanel(Transform canvasTransform)
        {
            var panel = CreatePanel("SummonScreenPanel", canvasTransform, new Color(0.2f, 0.15f, 0.22f, 0.95f));
            var result = CreateText(panel.transform, "ResultText", "Tap Summon", 28);
            var summonButton = CreateButton(panel.transform, "SummonButton", "Summon");
            var back = CreateButton(panel.transform, "BackButton", "Back");

            var controller = panel.AddComponent<SummonScreenController>();
            BindField(controller, "root", panel);
            BindField(controller, "resultText", result);
            BindField(controller, "summonButton", summonButton);
            BindField(controller, "backButton", back);

            return controller;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color backgroundColor, bool startInactive = true)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            go.GetComponent<Image>().color = backgroundColor;

            var layoutGroup = go.GetComponent<VerticalLayoutGroup>();
            layoutGroup.childControlWidth = true;
            layoutGroup.childControlHeight = false;
            layoutGroup.childForceExpandWidth = true;
            layoutGroup.childForceExpandHeight = false;
            layoutGroup.spacing = 16;
            layoutGroup.padding = new RectOffset(32, 32, 48, 32);

            // Top-level screens start hidden; GameBootstrap's states SetActive(true) the
            // one that's current. Nested sub-panels (like RosterPanel) pass false since
            // their visibility is governed entirely by their parent screen's active state.
            go.SetActive(!startInactive);

            return go;
        }

        private static TMP_Text CreateText(Transform parent, string name, string text, int fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            go.transform.SetParent(parent, false);

            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;

            var font = FindAnyFontAsset();
            if (font != null) tmp.font = font;

            go.GetComponent<LayoutElement>().preferredHeight = fontSize * 2.2f;

            return tmp;
        }

        private static Button CreateButton(Transform parent, string name, string label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);

            var image = go.GetComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.45f);

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;

            var layout = go.GetComponent<LayoutElement>();
            layout.preferredHeight = 84;
            layout.minHeight = 84;

            var labelText = CreateText(go.transform, "Label", label, 28);
            var labelRect = labelText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            Object.DestroyImmediate(labelText.GetComponent<LayoutElement>());

            return button;
        }

        private static TMP_FontAsset FindAnyFontAsset()
        {
            var guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (asset != null) return asset;
            }

            Debug.LogWarning(
                "SceneBuilder: no TMP_FontAsset found yet. Text will render blank until you run " +
                "Window > TextMeshPro > Import TMP Essential Resources, then Tools > Build Boot Scene again.");
            return null;
        }

        private static void BindField(Object target, string fieldName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"SceneBuilder: field '{fieldName}' not found on {target.GetType().Name}.");
                return;
            }
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedProperties();
        }
    }
}
