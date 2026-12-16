using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HouseOfSecret.Editor
{
    /// <summary>
    /// One-click Unity Editor builder that configures placeholder sprites, creates
    /// ScriptableObject databases & Clue assets, and builds CharacterSelect, Ballroom_Main,
    /// and VN_SandboxTest scenes wired according to the PRD.
    /// </summary>
    public static class HouseOfSecretProjectBuilder
    {
        private const string Root = "Assets/_Project";

        private static readonly Color AbyssalBlack = new Color(0.071f, 0.078f, 0.094f, 0.90f); // #121418
        private static readonly Color CrimsonVelvet = new Color(0.353f, 0.078f, 0.125f, 1f);   // #5A1420
        private static readonly Color CandleAmber = new Color(0.851f, 0.608f, 0.322f, 1f);     // #D99B52
        private static readonly Color GildedIvory = new Color(0.918f, 0.886f, 0.827f, 1f);     // #EAE2D3
        private static readonly Color SilverMirror = new Color(0.361f, 0.435f, 0.494f, 1f);    // #5C6F7E

        [MenuItem("HouseOfSecret/Setup Vertical Slice Scenes & Assets")]
        public static void SetupAll()
        {
            ConfigurePlaceholderTextures();
            var clues = CreateClueAssets();
            var charDb = CreateCharacterDatabase();
            var bgDb = CreateBackgroundDatabase();

            BuildCharacterSelectScene(charDb);
            BuildBallroomMainScene(charDb, bgDb, clues);
            BuildSandboxTestScene(charDb, bgDb);
            UpdateBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[HouseOfSecret] Setup Complete! Open Assets/_Project/Scenes/CharacterSelect.unity and press Play.");
        }

        private static void ConfigurePlaceholderTextures()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { $"{Root}/Art" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    changed = true;
                }

                if (path.Contains("/Characters/"))
                {
                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    if (settings.spriteAlignment != (int)SpriteAlignment.BottomCenter)
                    {
                        settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
                        importer.SetTextureSettings(settings);
                        changed = true;
                    }
                }

                if (changed) importer.SaveAndReimport();
            }
        }

        private static List<ClueDataSO> CreateClueAssets()
        {
            var list = new List<ClueDataSO>
            {
                CreateOrUpdateClue(
                    "Clue_MirrorAngle",
                    "Sudut Retakan Cermin",
                    "Retakan peluru tertancap di pantulan cermin; arah tembakan berasal dari Balkon Timur, bukan dari lantai Ballroom.",
                    $"{Root}/Art/UI/Clue_MirrorAngle.png"),
                CreateOrUpdateClue(
                    "Clue_LedgerPage",
                    "Halaman Buku Besar Robek",
                    "Memuat angka utang keluarga Vale yang dapat membuat Silver Palace bangkrut, ditandatangani Madame Elise Voss.",
                    $"{Root}/Art/UI/Clue_LedgerPage.png"),
                CreateOrUpdateClue(
                    "Clue_BalconyKey",
                    "Kunci Balkon Timur",
                    "Kunci pribadi Balkon Timur yang hanya dimiliki Madame Elise Voss—terungkap setelah ia keceplosan soal jarak pandang balkon.",
                    $"{Root}/Art/UI/Clue_BalconyKey.png")
            };
            return list;
        }

        private static ClueDataSO CreateOrUpdateClue(string id, string title, string desc, string iconPath)
        {
            string assetPath = $"{Root}/Data/Clues/{id}.asset";
            var clue = AssetDatabase.LoadAssetAtPath<ClueDataSO>(assetPath);
            if (clue == null)
            {
                clue = ScriptableObject.CreateInstance<ClueDataSO>();
                AssetDatabase.CreateAsset(clue, assetPath);
            }

            clue.clueID = id;
            clue.clueTitle = title;
            clue.description = desc;
            clue.icon = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
            EditorUtility.SetDirty(clue);
            return clue;
        }

        private static VNCharacterDatabaseSO CreateCharacterDatabase()
        {
            string path = $"{Root}/Data/VNCharacterDatabase.asset";
            var db = AssetDatabase.LoadAssetAtPath<VNCharacterDatabaseSO>(path);
            if (db == null)
            {
                db = ScriptableObject.CreateInstance<VNCharacterDatabaseSO>();
                AssetDatabase.CreateAsset(db, path);
            }

            db.characters = new List<CharacterDefinition>
            {
                new CharacterDefinition
                {
                    characterID = "johan",
                    displayName = "Johan Vale",
                    nameColor = new Color(0.32f, 0.18f, 0.05f, 1f), // Deep Bronze (readable on light silver plaque)
                    expressions = new List<CharacterExpressionEntry>
                    {
                        new CharacterExpressionEntry { expressionKey = "neutral", sprite = LoadSprite($"{Root}/Art/Characters/Johan_Neutral.png") },
                        new CharacterExpressionEntry { expressionKey = "dying", sprite = LoadSprite($"{Root}/Art/Characters/Johan_Dying.png") }
                    }
                },
                new CharacterDefinition
                {
                    characterID = "nora",
                    displayName = "Nora Vale",
                    nameColor = new Color(0.071f, 0.078f, 0.094f, 1f), // Abyssal Black
                    expressions = new List<CharacterExpressionEntry>
                    {
                        new CharacterExpressionEntry { expressionKey = "neutral", sprite = LoadSprite($"{Root}/Art/Characters/Nora_Neutral.png") },
                        new CharacterExpressionEntry { expressionKey = "dying", sprite = LoadSprite($"{Root}/Art/Characters/Nora_Dying.png") }
                    }
                },
                new CharacterDefinition
                {
                    characterID = "voss",
                    displayName = "Madame Elise Voss",
                    nameColor = CrimsonVelvet, // #5A1420 Crimson Velvet
                    expressions = new List<CharacterExpressionEntry>
                    {
                        new CharacterExpressionEntry { expressionKey = "neutral", sprite = LoadSprite($"{Root}/Art/Characters/Voss_Neutral.png") },
                        new CharacterExpressionEntry { expressionKey = "suspicious", sprite = LoadSprite($"{Root}/Art/Characters/Voss_Suspicious.png") },
                        new CharacterExpressionEntry { expressionKey = "shocked", sprite = LoadSprite($"{Root}/Art/Characters/Voss_Shocked.png") },
                        new CharacterExpressionEntry { expressionKey = "smirk", sprite = LoadSprite($"{Root}/Art/Characters/Voss_Smirk.png") }
                    }
                }
            };

            EditorUtility.SetDirty(db);
            return db;
        }

        private static VNBackgroundDatabaseSO CreateBackgroundDatabase()
        {
            string path = $"{Root}/Data/VNBackgroundDatabase.asset";
            var db = AssetDatabase.LoadAssetAtPath<VNBackgroundDatabaseSO>(path);
            if (db == null)
            {
                db = ScriptableObject.CreateInstance<VNBackgroundDatabaseSO>();
                AssetDatabase.CreateAsset(db, path);
            }

            db.backgrounds = new List<BackgroundDefinition>
            {
                new BackgroundDefinition { bgID = "ballroom_real", sprite = LoadSprite($"{Root}/Art/Backgrounds/BG_Ballroom_Real.png") },
                new BackgroundDefinition { bgID = "ballroom_mirror", sprite = LoadSprite($"{Root}/Art/Backgrounds/BG_Ballroom_Mirror.png") },
                new BackgroundDefinition { bgID = "black", sprite = LoadSprite($"{Root}/Art/Backgrounds/BG_Black.png") }
            };

            EditorUtility.SetDirty(db);
            return db;
        }

        private static void BuildCharacterSelectScene(VNCharacterDatabaseSO charDb)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = CreateMainCamera();
            CreateEventSystem();
            var canvas = CreateBaseCanvas("MainCanvas", cam);

            // Background
            var bg = CreatePanel("BG", canvas.transform, new Color(0.071f, 0.078f, 0.094f, 1f));
            StretchFull(bg);

            // Header
            var header = CreateText("Title", canvas.transform, "HOUSE OF SECRET — PILIH KARAKTER", 44, CandleAmber, TextAlignmentOptions.Center);
            var hr = header.GetComponent<RectTransform>();
            hr.anchorMin = new Vector2(0.1f, 0.86f);
            hr.anchorMax = new Vector2(0.9f, 0.96f);
            hr.offsetMin = Vector2.zero;
            hr.offsetMax = Vector2.zero;

            var (johanBtn, johanBdr) = CreateCharacterCard(
                canvas.transform,
                "JohanPanel",
                new Vector2(0.08f, 0.12f),
                new Vector2(0.47f, 0.82f),
                charDb.GetSprite("johan", "neutral"),
                "JOHAN VALE (Adik)",
                "Kemampuan: CHARM (-5 Composure ekstra pada opsi [Empati])\nKelemahan: Mudah terprovokasi\nNora tewas di depan matamu.");

            var (noraBtn, noraBdr) = CreateCharacterCard(
                canvas.transform,
                "NoraPanel",
                new Vector2(0.53f, 0.12f),
                new Vector2(0.92f, 0.82f),
                charDb.GetSprite("nora", "neutral"),
                "NORA VALE (Kakak)",
                "Kemampuan: DEDUCTION (Kontradiksi ditandai otomatis di Backlog)\nKelemahan: Lambat percaya\nJohan tewas di depan matamu.");

            var uiCtrl = canvas.gameObject.AddComponent<CharacterSelectUI>();
            uiCtrl.ConfigureReferences(johanBtn, johanBdr, noraBtn, noraBdr);

            EditorSceneManager.SaveScene(scene, $"{Root}/Scenes/CharacterSelect.unity");
        }

        private static void BuildBallroomMainScene(VNCharacterDatabaseSO charDb, VNBackgroundDatabaseSO bgDb, List<ClueDataSO> clues)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = CreateMainCamera();
            var camShake = cam.gameObject.AddComponent<CameraShakeEffect>();
            CreateEventSystem();

            var managersGo = new GameObject("Managers");
            managersGo.AddComponent<GameInputHandler>();
            var audioMgr = managersGo.AddComponent<AudioManager>();
            audioMgr.ConfigureClips(
                new List<AudioClipEntry>
                {
                    new AudioClipEntry { clipID = "BGM_Prologue_PianoBox", clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Audio/BGM/Measured Delicacy.mp3") },
                    new AudioClipEntry { clipID = "BGM_InterrogationLoop", clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Audio/BGM/The Interrogation Chair.mp3") }
                },
                new List<AudioClipEntry>
                {
                    new AudioClipEntry { clipID = "SFX_Gunshot", clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Audio/SFX/Tembakan Tunggal dengan Yelp Singkat.mp3") },
                    new AudioClipEntry { clipID = "SFX_GlassShatter", clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Audio/SFX/Pecahan Cermin Berderai.mp3") }
                });
            var stageCtrl = managersGo.AddComponent<VNStageController>();
            var dialogueMgr = managersGo.AddComponent<DialogueManager>();
            var choiceHandler = managersGo.AddComponent<ChoiceHandler>();
            var backlogMgr = managersGo.AddComponent<BacklogManager>();
            var mirrorCtrl = managersGo.AddComponent<MirrorModeController>();
            var invMgr = managersGo.AddComponent<InvestigationManager>();
            var caseBoard = managersGo.AddComponent<CaseBoardUI>();
            var hudCtrl = managersGo.AddComponent<HUDController>();
            var deductionUI = managersGo.AddComponent<DeductionPanelUI>();
            var runner = managersGo.AddComponent<VNScriptRunner>();
            var orchestrator = managersGo.AddComponent<BallroomSceneOrchestrator>();

            var canvas = CreateBaseCanvas("MainCanvas", cam);

            // 1. Background Layer
            var bgPrimary = CreateImage("BG_Primary", canvas.transform, bgDb.GetBackground("ballroom_real"));
            StretchFull(bgPrimary.rectTransform);
            var bgOverlay = CreateImage("BG_Overlay", canvas.transform, null);
            StretchFull(bgOverlay.rectTransform);
            bgOverlay.enabled = false;

            // 2. Character Stage
            var charStage = new GameObject("CharacterStage", typeof(RectTransform));
            charStage.transform.SetParent(canvas.transform, false);
            StretchFull(charStage.GetComponent<RectTransform>());
            stageCtrl.ConfigureReferences(charDb, bgDb, bgPrimary, bgOverlay, charStage.GetComponent<RectTransform>());

            // 3. Investigation Hotspots Overlay
            var invOverlay = new GameObject("InvestigationOverlay", typeof(RectTransform));
            invOverlay.transform.SetParent(canvas.transform, false);
            StretchFull(invOverlay.GetComponent<RectTransform>());

            var realGroup = new GameObject("RealHotspots", typeof(RectTransform));
            realGroup.transform.SetParent(invOverlay.transform, false);
            StretchFull(realGroup.GetComponent<RectTransform>());

            var mirrorGroup = new GameObject("MirrorHotspots", typeof(RectTransform));
            mirrorGroup.transform.SetParent(invOverlay.transform, false);
            StretchFull(mirrorGroup.GetComponent<RectTransform>());

            var ledgerHotspot = CreateHotspot(realGroup.transform, "Hotspot_Ledger", new Vector2(0.22f, 0.32f), new Vector2(0.42f, 0.44f), "Periksa Saku Jas Saudara", "Clue_LedgerPage", "inspect_ledger_clue", false);
            var mirrorHotspot = CreateHotspot(mirrorGroup.transform, "Hotspot_Mirror", new Vector2(0.56f, 0.34f), new Vector2(0.78f, 0.46f), "Periksa Retakan Cermin (Pantulan)", "Clue_MirrorAngle", "inspect_mirror_clue", true);

            var proceedBtn = CreateSimpleButton(invOverlay.transform, "ProceedInterrogationBtn", new Vector2(0.35f, 0.14f), new Vector2(0.65f, 0.22f), "Mulai Interogasi Madame Voss", CrimsonVelvet);

            invMgr.ConfigureReferences(runner, mirrorCtrl, invOverlay, proceedBtn, new List<InvestigationHotspot> { ledgerHotspot, mirrorHotspot });

            // 4. Top Interrogation HUD
            var hudBar = CreatePanel("TopHUD", canvas.transform, new Color(0.071f, 0.078f, 0.094f, 0.78f));
            hudBar.anchorMin = new Vector2(0f, 0.90f);
            hudBar.anchorMax = new Vector2(1f, 1f);
            hudBar.offsetMin = Vector2.zero;
            hudBar.offsetMax = Vector2.zero;

            var (slider, fillImg) = CreateComposureSlider(hudBar);
            var compTxt = CreateText("ComposureText", hudBar, "Composure: 100/100", 24, GildedIvory, TextAlignmentOptions.MidlineLeft);
            SetAnchors(compTxt.rectTransform, 0.02f, 0.55f, 0.32f, 0.95f);

            var turnTxt = CreateText("TurnCounterText", hudBar, "Sisa Waktu: 6 Giliran", 26, CandleAmber, TextAlignmentOptions.MidlineRight);
            SetAnchors(turnTxt.rectTransform, 0.65f, 0.1f, 0.98f, 0.9f);

            // Utility Buttons (Mirror Toggle, Case Board, Backlog) using new cropped UI icons
            var mirrorIconSprite = LoadSprite($"{Root}/Art/UI/UI_Icon_Mirror.png");
            var caseIconSprite = LoadSprite($"{Root}/Art/UI/UI_Icon_CaseBoard.png");
            var backlogIconSprite = LoadSprite($"{Root}/Art/UI/UI_Icon_Backlog.png");
            var dialogueBoxSprite = LoadSprite($"{Root}/Art/UI/UI_DialogueBox.png");
            var choiceBtnSprite = LoadSprite($"{Root}/Art/UI/UI_ChoiceButton.png");

            var mirrorBtn = CreateIconButton(canvas.transform, "MirrorToggleBtn", new Vector2(0.88f, 0.31f), new Vector2(0.96f, 0.44f), mirrorIconSprite, "Cermin [M]");
            mirrorBtn.onClick.AddListener(mirrorCtrl.ToggleMirrorMode);
            mirrorCtrl.ConfigureReferences(bgPrimary, bgOverlay, bgDb.GetBackground("ballroom_real"), bgDb.GetBackground("ballroom_mirror"), realGroup, mirrorGroup, mirrorBtn.GetComponent<Image>());

            var caseBtn = CreateIconButton(canvas.transform, "CaseBoardBtn", new Vector2(0.79f, 0.31f), new Vector2(0.87f, 0.44f), caseIconSprite, "Bukti [Tab]");
            caseBtn.onClick.AddListener(caseBoard.TogglePanel);

            var backlogBtn = CreateIconButton(canvas.transform, "BacklogBtn", new Vector2(0.70f, 0.31f), new Vector2(0.78f, 0.44f), backlogIconSprite, "Backlog [H]");
            backlogBtn.onClick.AddListener(backlogMgr.TogglePanel);

            // 5. Dialogue Box (Bottom 30%) using UI_DialogueBox.png
            var dialogueRoot = CreatePanel("DialogueBox", canvas.transform, dialogueBoxSprite != null ? Color.white : AbyssalBlack);
            if (dialogueBoxSprite != null) dialogueRoot.GetComponent<Image>().sprite = dialogueBoxSprite;
            SetAnchors(dialogueRoot, 0.04f, 0.02f, 0.96f, 0.31f);
            var advanceBtn = dialogueRoot.gameObject.AddComponent<Button>();
            advanceBtn.transition = Selectable.Transition.None;

            Color dlgBodyColor = dialogueBoxSprite != null ? new Color(0.071f, 0.078f, 0.094f, 1f) : GildedIvory;
            Color dlgSpeakerColor = dialogueBoxSprite != null ? CrimsonVelvet : CandleAmber;

            var speakerTmp = CreateText("SpeakerName", dialogueRoot, "", 28, dlgSpeakerColor, TextAlignmentOptions.Center);
            speakerTmp.fontStyle = FontStyles.Bold;
            SetAnchors(speakerTmp.rectTransform, 0.06f, 0.79f, 0.35f, 0.96f);

            var bodyTmp = CreateText("DialogueBody", dialogueRoot, "", 28, dlgBodyColor, TextAlignmentOptions.TopLeft);
            SetAnchors(bodyTmp.rectTransform, 0.04f, 0.14f, 0.95f, 0.72f);

            var indicatorTmp = CreateText("ContinueIndicator", dialogueRoot, "▼ Klik / Space", 20, CrimsonVelvet, TextAlignmentOptions.BottomRight);
            SetAnchors(indicatorTmp.rectTransform, 0.75f, 0.06f, 0.95f, 0.20f);

            dialogueMgr.ConfigureReferences(dialogueRoot.gameObject, speakerTmp, bodyTmp, indicatorTmp.gameObject, advanceBtn, backlogMgr);

            // 6. Choice Container (Center)
            var choiceRoot = new GameObject("ChoiceContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choiceRoot.transform.SetParent(canvas.transform, false);
            var cr = choiceRoot.GetComponent<RectTransform>();
            SetAnchors(cr, 0.16f, 0.38f, 0.84f, 0.78f);
            var vlg = choiceRoot.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 16f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            choiceHandler.ConfigureReferences(choiceRoot, choiceRoot.transform, null, choiceBtnSprite);

            // 7. Backlog Overlay
            var (backlogRoot, backlogContent, backlogScroll) = CreateBacklogOverlay(canvas.transform);
            backlogMgr.ConfigureReferences(backlogRoot, backlogContent, backlogScroll);

            // 8. Case Board Overlay
            var (cbRoot, cbContainer, cbEmpty) = CreateCaseBoardOverlay(canvas.transform);
            caseBoard.ConfigureReferences(clues, cbRoot, cbContainer, cbEmpty);

            // 9. Deduction Overlay
            var (dedRoot, dedContainer, dedSubmit, dedInfo) = CreateDeductionOverlay(canvas.transform);
            deductionUI.ConfigureReferences(runner, caseBoard, dedRoot, dedContainer, dedSubmit, dedInfo);

            // 10. Title Card Overlay
            var titleRoot = CreatePanel("TitleCardOverlay", canvas.transform, new Color(0.071f, 0.078f, 0.094f, 0.98f));
            StretchFull(titleRoot);
            var titleTxt = CreateText("TitleCardText", titleRoot, "HOUSE OF SECRET", 64, CandleAmber, TextAlignmentOptions.Center);
            StretchFull(titleTxt.rectTransform);
            hudCtrl.ConfigureReferences(slider, fillImg, compTxt, turnTxt, titleRoot.gameObject, titleTxt);

            // 11. Load all 4 .vn Scripts into VNScriptRunner
            var scripts = new List<TextAsset>
            {
                AssetDatabase.LoadAssetAtPath<TextAsset>($"{Root}/Data/VNScripts/01_prologue.vn"),
                AssetDatabase.LoadAssetAtPath<TextAsset>($"{Root}/Data/VNScripts/02_investigation.vn"),
                AssetDatabase.LoadAssetAtPath<TextAsset>($"{Root}/Data/VNScripts/03_interrogation_voss.vn"),
                AssetDatabase.LoadAssetAtPath<TextAsset>($"{Root}/Data/VNScripts/04_endings.vn")
            };
            runner.ConfigureReferences(stageCtrl, dialogueMgr, choiceHandler, scripts, "prologue_start");
            orchestrator.ConfigureReferences(runner, audioMgr, camShake, hudCtrl, mirrorCtrl, caseBoard, backlogMgr, mirrorBtn, caseBtn, backlogBtn);

            EditorSceneManager.SaveScene(scene, $"{Root}/Scenes/Ballroom_Main.unity");
        }

        private static void BuildSandboxTestScene(VNCharacterDatabaseSO charDb, VNBackgroundDatabaseSO bgDb)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = CreateMainCamera();
            CreateEventSystem();

            var managersGo = new GameObject("SandboxManagers");
            managersGo.AddComponent<GameInputHandler>();
            var stageCtrl = managersGo.AddComponent<VNStageController>();
            var dialogueMgr = managersGo.AddComponent<DialogueManager>();
            var choiceHandler = managersGo.AddComponent<ChoiceHandler>();
            var backlogMgr = managersGo.AddComponent<BacklogManager>();
            var runner = managersGo.AddComponent<VNScriptRunner>();

            var canvas = CreateBaseCanvas("SandboxCanvas", cam);
            var bgPrimary = CreateImage("BG_Primary", canvas.transform, bgDb.GetBackground("ballroom_real"));
            StretchFull(bgPrimary.rectTransform);
            var bgOverlay = CreateImage("BG_Overlay", canvas.transform, null);
            StretchFull(bgOverlay.rectTransform);
            bgOverlay.enabled = false;

            var charStage = new GameObject("CharacterStage", typeof(RectTransform));
            charStage.transform.SetParent(canvas.transform, false);
            StretchFull(charStage.GetComponent<RectTransform>());
            stageCtrl.ConfigureReferences(charDb, bgDb, bgPrimary, bgOverlay, charStage.GetComponent<RectTransform>());

            var dialogueRoot = CreatePanel("DialogueBox", canvas.transform, AbyssalBlack);
            SetAnchors(dialogueRoot, 0.04f, 0.03f, 0.96f, 0.30f);
            var advanceBtn = dialogueRoot.gameObject.AddComponent<Button>();
            advanceBtn.transition = Selectable.Transition.None;
            var speakerTmp = CreateText("SpeakerName", dialogueRoot, "", 30, CandleAmber, TextAlignmentOptions.MidlineLeft);
            SetAnchors(speakerTmp.rectTransform, 0.03f, 0.72f, 0.60f, 0.94f);
            var bodyTmp = CreateText("DialogueBody", dialogueRoot, "", 28, GildedIvory, TextAlignmentOptions.TopLeft);
            SetAnchors(bodyTmp.rectTransform, 0.03f, 0.14f, 0.95f, 0.70f);
            var indicatorTmp = CreateText("ContinueIndicator", dialogueRoot, "▼", 20, CandleAmber, TextAlignmentOptions.BottomRight);
            SetAnchors(indicatorTmp.rectTransform, 0.85f, 0.04f, 0.97f, 0.20f);
            dialogueMgr.ConfigureReferences(dialogueRoot.gameObject, speakerTmp, bodyTmp, indicatorTmp.gameObject, advanceBtn, backlogMgr);

            var choiceRoot = new GameObject("ChoiceContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choiceRoot.transform.SetParent(canvas.transform, false);
            SetAnchors(choiceRoot.GetComponent<RectTransform>(), 0.18f, 0.38f, 0.82f, 0.78f);
            var vlg = choiceRoot.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 16f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            choiceHandler.ConfigureReferences(choiceRoot, choiceRoot.transform);

            var (backlogRoot, backlogContent, backlogScroll) = CreateBacklogOverlay(canvas.transform);
            backlogMgr.ConfigureReferences(backlogRoot, backlogContent, backlogScroll);

            var sandboxScript = AssetDatabase.LoadAssetAtPath<TextAsset>($"{Root}/Data/VNScripts/test_sandbox.vn");
            runner.ConfigureReferences(stageCtrl, dialogueMgr, choiceHandler, new List<TextAsset> { sandboxScript }, "sandbox_start");

            EditorSceneManager.SaveScene(scene, $"{Root}/Scenes/VN_SandboxTest.unity");
        }

        private static void UpdateBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{Root}/Scenes/CharacterSelect.unity", true),
                new EditorBuildSettingsScene($"{Root}/Scenes/Ballroom_Main.unity", true)
            };
        }

        #region UI Factory Helpers
        private static Camera CreateMainCamera()
        {
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = new Color(0.071f, 0.078f, 0.094f, 1f);
            camGo.transform.position = new Vector3(0, 0, -10);
            return cam;
        }

        private static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.transform.position = Vector3.zero;
        }

        private static Canvas CreateBaseCanvas(string name, Camera cam)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.sortingLayerName = "UI";

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static RectTransform CreatePanel(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = false;
            img.raycastTarget = false;
            return img;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static Button CreateIconButton(Transform parent, string name, Vector2 min, Vector2 max, Sprite iconSprite, string caption)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            SetAnchors(rect, min.x, min.y, max.x, max.y);

            var img = go.GetComponent<Image>();
            if (iconSprite != null)
            {
                img.sprite = iconSprite;
                img.preserveAspect = true;
                img.color = Color.white;
            }
            else
            {
                img.color = AbyssalBlack;
            }

            var txt = CreateText("Caption", go.transform, caption, 18, GildedIvory, TextAlignmentOptions.Bottom);
            txt.fontStyle = FontStyles.Bold;
            SetAnchors(txt.rectTransform, -0.15f, -0.22f, 1.15f, 0.10f);
            return go.GetComponent<Button>();
        }

        private static Button CreateSimpleButton(Transform parent, string name, Vector2 min, Vector2 max, string label, Color bgColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            SetAnchors(rect, min.x, min.y, max.x, max.y);
            go.GetComponent<Image>().color = bgColor;

            var txt = CreateText("Label", go.transform, label, 22, GildedIvory, TextAlignmentOptions.Center);
            StretchFull(txt.rectTransform);
            return go.GetComponent<Button>();
        }

        private static (Button, Image) CreateCharacterCard(Transform parent, string name, Vector2 min, Vector2 max, Sprite portrait, string title, string desc)
        {
            var border = CreatePanel(name, parent, SilverMirror);
            SetAnchors(border, min.x, min.y, max.x, max.y);
            var btn = border.gameObject.AddComponent<Button>();

            var inner = CreatePanel("Inner", border, AbyssalBlack);
            inner.anchorMin = Vector2.zero;
            inner.anchorMax = Vector2.one;
            inner.offsetMin = new Vector2(8, 8);
            inner.offsetMax = new Vector2(-8, -8);

            var img = CreateImage("Portrait", inner, portrait);
            img.preserveAspect = true;
            SetAnchors(img.rectTransform, 0.1f, 0.34f, 0.9f, 0.96f);

            var t = CreateText("Name", inner, title, 32, CandleAmber, TextAlignmentOptions.Center);
            SetAnchors(t.rectTransform, 0.05f, 0.24f, 0.95f, 0.34f);

            var d = CreateText("Desc", inner, desc, 20, GildedIvory, TextAlignmentOptions.Top);
            SetAnchors(d.rectTransform, 0.06f, 0.04f, 0.94f, 0.23f);

            return (btn, border.GetComponent<Image>());
        }

        private static InvestigationHotspot CreateHotspot(Transform parent, string name, Vector2 min, Vector2 max, string label, string clueID, string vnLabel, bool mirrorOnly)
        {
            var btn = CreateSimpleButton(parent, name, min, max, label, mirrorOnly ? SilverMirror : CandleAmber);
            var hs = btn.gameObject.AddComponent<InvestigationHotspot>();
            hs.Configure(name, clueID, vnLabel, mirrorOnly);
            return hs;
        }

        private static (Slider, Image) CreateComposureSlider(Transform parent)
        {
            var go = new GameObject("ComposureSlider", typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            SetAnchors(rect, 0.02f, 0.15f, 0.34f, 0.48f);

            var bg = CreatePanel("Background", go.transform, new Color(0.15f, 0.16f, 0.18f, 1f));
            StretchFull(bg);

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            StretchFull(fillArea.GetComponent<RectTransform>());

            var fill = CreatePanel("Fill", fillArea.transform, SilverMirror);
            StretchFull(fill);

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fill;
            slider.interactable = false;
            slider.minValue = 0;
            slider.maxValue = 100;
            slider.value = 100;

            return (slider, fill.GetComponent<Image>());
        }

        private static (GameObject, Transform, ScrollRect) CreateBacklogOverlay(Transform parent)
        {
            var root = CreatePanel("BacklogOverlay", parent, new Color(0.05f, 0.06f, 0.08f, 0.95f));
            StretchFull(root);

            var header = CreateText("Header", root, "BACKLOG — RIWAYAT PERCAKAPAN (Tekan H untuk Tutup)", 30, CandleAmber, TextAlignmentOptions.Center);
            SetAnchors(header.rectTransform, 0.05f, 0.88f, 0.95f, 0.96f);

            var scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(Mask));
            scrollGo.transform.SetParent(root, false);
            SetAnchors(scrollGo.GetComponent<RectTransform>(), 0.08f, 0.08f, 0.92f, 0.85f);
            scrollGo.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.11f, 0.9f);
            scrollGo.GetComponent<Mask>().showMaskGraphic = true;

            var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(scrollGo.transform, false);
            var cr = contentGo.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0, 1);
            cr.anchorMax = new Vector2(1, 1);
            cr.pivot = new Vector2(0.5f, 1f);
            var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 16, 16);
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            contentGo.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.content = cr;
            scroll.horizontal = false;
            scroll.vertical = true;

            return (root.gameObject, contentGo.transform, scroll);
        }

        private static (GameObject, Transform, TMP_Text) CreateCaseBoardOverlay(Transform parent)
        {
            var root = CreatePanel("CaseBoardOverlay", parent, new Color(0.05f, 0.06f, 0.08f, 0.95f));
            StretchFull(root);

            var header = CreateText("Header", root, "CASE BOARD — KOLEKSI BUKTI (Tekan Tab untuk Tutup)", 30, CandleAmber, TextAlignmentOptions.Center);
            SetAnchors(header.rectTransform, 0.05f, 0.86f, 0.95f, 0.95f);

            var container = new GameObject("CardContainer", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            container.transform.SetParent(root, false);
            SetAnchors(container.GetComponent<RectTransform>(), 0.08f, 0.16f, 0.92f, 0.80f);
            var hlg = container.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 32f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            var empty = CreateText("EmptyText", root, "Belum ada bukti yang dikumpulkan.", 26, SilverMirror, TextAlignmentOptions.Center);
            SetAnchors(empty.rectTransform, 0.2f, 0.45f, 0.8f, 0.55f);

            return (root.gameObject, container.transform, empty);
        }

        private static (GameObject, Transform, Button, TMP_Text) CreateDeductionOverlay(Transform parent)
        {
            var root = CreatePanel("DeductionOverlay", parent, new Color(0.05f, 0.06f, 0.08f, 0.96f));
            StretchFull(root);

            var header = CreateText("Header", root, "KONFRONTASI AKHIR — AJUKAN 1 BUKTI UTAMA", 34, CandleAmber, TextAlignmentOptions.Center);
            SetAnchors(header.rectTransform, 0.05f, 0.85f, 0.95f, 0.94f);

            var container = new GameObject("DeductionCards", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            container.transform.SetParent(root, false);
            SetAnchors(container.GetComponent<RectTransform>(), 0.08f, 0.34f, 0.92f, 0.78f);
            var hlg = container.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 28f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            var info = CreateText("InfoText", root, "Pilih 1 bukti.", 24, GildedIvory, TextAlignmentOptions.Center);
            SetAnchors(info.rectTransform, 0.1f, 0.22f, 0.9f, 0.30f);

            var submit = CreateSimpleButton(root, "SubmitEvidenceBtn", new Vector2(0.35f, 0.08f), new Vector2(0.65f, 0.18f), "AJUKAN TUDUHAN", CrimsonVelvet);
            return (root.gameObject, container.transform, submit, info);
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetAnchors(RectTransform rect, float minX, float minY, float maxX, float maxY)
        {
            rect.anchorMin = new Vector2(minX, minY);
            rect.anchorMax = new Vector2(maxX, maxY);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        #endregion
    }
}
