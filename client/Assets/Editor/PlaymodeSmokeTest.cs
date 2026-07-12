using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// Opens Boot.unity, enters Play mode, lets GameBootstrap run for a few frames,
    /// then checks: no error/exception logs, MainMenuPanel is active, and a save file
    /// was written. Reports pass/fail via process exit code so it can run headlessly.
    ///
    /// Entering/exiting Play mode triggers a full domain reload (all static fields and
    /// event subscriptions reset), so state that must survive that is kept in
    /// SessionState rather than static fields, and subscriptions are re-registered by
    /// the [InitializeOnLoad] constructor below, which reruns after every reload.
    /// </summary>
    [InitializeOnLoad]
    public static class PlaymodeSmokeTest
    {
        private const string ActiveKey = "PlaymodeSmokeTest.Active";
        private const string PhaseKey = "PlaymodeSmokeTest.Phase";
        private const string ProblemsKey = "PlaymodeSmokeTest.Problems";
        private const string FramesKey = "PlaymodeSmokeTest.FramesWaited";
        private const int FramesToWait = 30;

        static PlaymodeSmokeTest()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.update += OnUpdate;
            Application.logMessageReceived += OnLogMessage;
        }

        [MenuItem("Tools/Run Playmode Smoke Test")]
        public static void RunSmokeTest()
        {
            SessionState.SetBool(ActiveKey, true);
            SessionState.SetString(PhaseKey, "WaitingForPlayMode");
            SessionState.SetString(ProblemsKey, string.Empty);
            SessionState.SetInt(FramesKey, 0);

            EditorSceneManager.OpenScene("Assets/Scenes/Boot.unity");
            Debug.Log("PlaymodeSmokeTest: entering play mode.");
            EditorApplication.EnterPlaymode();
        }

        private static void OnLogMessage(string logString, string stackTrace, LogType type)
        {
            if (!SessionState.GetBool(ActiveKey, false)) return;
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;

            AppendProblem($"[{type}] {logString}");
        }

        private static void AppendProblem(string problem)
        {
            var existing = SessionState.GetString(ProblemsKey, string.Empty);
            SessionState.SetString(ProblemsKey, existing + problem + "\n");
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (!SessionState.GetBool(ActiveKey, false)) return;

            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetString(PhaseKey, string.Empty) == "WaitingForPlayMode")
            {
                SessionState.SetString(PhaseKey, "WaitingForFrames");
                SessionState.SetInt(FramesKey, 0);
            }
            else if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetString(PhaseKey, string.Empty) == "WaitingForEditMode")
            {
                SessionState.SetBool(ActiveKey, false);
                FinishAndExit();
            }
        }

        private static void OnUpdate()
        {
            if (!SessionState.GetBool(ActiveKey, false)) return;
            if (SessionState.GetString(PhaseKey, string.Empty) != "WaitingForFrames") return;

            int frames = SessionState.GetInt(FramesKey, 0) + 1;
            SessionState.SetInt(FramesKey, frames);
            if (frames < FramesToWait) return;

            SessionState.SetString(PhaseKey, "WaitingForEditMode");
            Verify();
            EditorApplication.isPlaying = false;
        }

        private static void Verify()
        {
            var mainMenu = GameObject.Find("MainMenuPanel");
            bool mainMenuActive = mainMenu != null && mainMenu.activeSelf;
            if (!mainMenuActive) AppendProblem("MainMenuPanel was not found or not active after boot.");

            var savePath = Path.Combine(Application.persistentDataPath, "save.json");
            bool saveExists = File.Exists(savePath);
            if (!saveExists) AppendProblem("save.json was not created at " + savePath);

            Debug.Log($"PlaymodeSmokeTest: MainMenuPanel active = {mainMenuActive}, save.json exists = {saveExists} ({savePath})");
        }

        private static void FinishAndExit()
        {
            var problemsRaw = SessionState.GetString(ProblemsKey, string.Empty);
            var problems = problemsRaw.Split(new[] { '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

            if (problems.Length == 0)
            {
                Debug.Log("PlaymodeSmokeTest: PASSED - no errors, main menu reached, save file created.");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError("PlaymodeSmokeTest: FAILED with " + problems.Length + " problem(s):");
                foreach (var problem in problems)
                {
                    Debug.LogError("  - " + problem);
                }
                EditorApplication.Exit(1);
            }
        }
    }
}
