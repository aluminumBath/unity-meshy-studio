#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace UnityMeshyStudio.Editor
{
    public sealed class MeshyAboutWindow : EditorWindow
    {
        private int tab;
        private static int guide, guideStep;
        private static bool guideFinished;
        private Vector2 scroll;
        private AppChangelogHistory history;
        private static readonly string[] Tabs = { "About", "Help", "Changelog", "Guides", "Feedback" };

        [MenuItem("Tools/Meshy/About & Help")]
        public static void Open() => GetWindow<MeshyAboutWindow>(true, "Meshy · About & Help").Show();

        private void OnEnable()
        {
            minSize = new Vector2(480, 360);
            AppChangelogBuild.Generate();
            history = AppChangelog.Load();
        }

        private static readonly string[] GuideNames = { "Validate an imported asset", "Review a rig and prefab", "Report an issue" };
        private static readonly string[][] GuideSteps =
        {
            new[] { "Select the generated model or prefab in Unity's Project window.", "Open Tools > Meshy > Validate Generated Asset. Set Model or Prefab to the selected asset, then click Validate.", "Read each finding. Review scale, materials, references and any rig warning before accepting the asset.", "Correct the relevant import settings, then run Validate again and inspect the asset in your intended scene." },
            new[] { "Select the imported model and inspect the Model Importer. Verify scale and material assignments.", "For a Humanoid rig, open Rig configuration and check required bones and the avatar pose. Keep Generic unless Humanoid is appropriate.", "Open the prefab and inspect missing references, colliders, LODGroup and Animator. Test the result in a scene before release." },
            new[] { "Reproduce the failure and record your Unity version, action, expected result and actual behavior.", "Switch to Changelog and note the history revision. This window retains your guide position when changing tabs.", "Switch to Feedback, open the GitHub issue link, and review and submit the report yourself. Exclude API keys and private assets." }
        };

        private void DrawGuide(GUIStyle body)
        {
            int selected = EditorGUILayout.Popup("Workflow", guide, GuideNames);
            if (selected != guide) { guide = selected; guideStep = 0; guideFinished = false; }
            string[] steps = GuideSteps[guide];
            EditorGUILayout.Space(10);
            EditorGUI.ProgressBar(GUILayoutUtility.GetRect(1, 22, GUILayout.ExpandWidth(true)),
                (guideStep + 1f) / steps.Length, guideFinished ? "Guide complete" : "Step " + (guideStep + 1) + " of " + steps.Length);
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField(guideFinished ? "Walkthrough complete. Review the result in Unity or restart. No project action ran automatically." : steps[guideStep], body);
            EditorGUILayout.Space(10);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(guideStep == 0 && !guideFinished))
                    if (GUILayout.Button("Back")) { guideStep = Mathf.Max(0, guideStep - 1); guideFinished = false; }
                using (new EditorGUI.DisabledScope(guideFinished))
                    if (GUILayout.Button(guideStep == steps.Length - 1 ? "Finish guide" : "Next step"))
                    { if (guideStep == steps.Length - 1) guideFinished = true; else guideStep++; }
                if (GUILayout.Button("Restart")) { guideStep = 0; guideFinished = false; }
            }
            if (guide == 0 && GUILayout.Button("Show asset validator")) MeshyValidationWindow.Open();
        }

        private void OnGUI()
        {
            tab = GUILayout.Toolbar(tab, Tabs);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            var body = new GUIStyle(EditorStyles.wordWrappedLabel) { richText = false };
            if (tab == 0)
            {
                EditorGUILayout.LabelField("Unity Meshy Studio", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("Tools for generating, importing and validating Meshy assets in Unity. Generated assets still need artistic, rig and gameplay review before release.", body);
            }
            else if (tab == 1)
            {
                EditorGUILayout.LabelField("Getting started", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("Use the configured Meshy workflow to create or retrieve an asset. Import it into Unity with the project's import profile, then select Tools > Meshy > Validate Generated Asset. Check rig mapping, materials, colliders and references before using a generated prefab in a scene.", body);
                if (GUILayout.Button("Open asset validator")) MeshyValidationWindow.Open();
                EditorGUILayout.LabelField("This window bundles recent source commits. Refresh Changelog works in this plugin's source checkout; imported copies keep the packaged snapshot and never read the host game's history.", body);
            }
            else if (tab == 2)
            {
                if (history == null) EditorGUILayout.HelpBox("No commit history is bundled with this package.", MessageType.Info);
                else
                {
                    EditorGUILayout.LabelField("History through " + AppChangelog.Short(history.sourceRevision), EditorStyles.boldLabel);
                    EditorGUILayout.LabelField(history.historyKind == "snapshot" ? "Bundled source snapshot" : "Collected from this source checkout", body);
                    if (history.historyLimited) EditorGUILayout.LabelField("Only available recent history is included.", body);
                    foreach (var entry in history.entries)
                    {
                        EditorGUILayout.Space(10);
                        EditorGUILayout.LabelField(entry.subject ?? "", body);
                        EditorGUILayout.LabelField(AppChangelog.Date(entry.date) + " · " + AppChangelog.Short(entry.sha), EditorStyles.miniLabel);
                    }
                }
            }
            else if (tab == 3) DrawGuide(body);
            else
            {
                EditorGUILayout.LabelField("Issues and suggestions", EditorStyles.boldLabel);
                EditorGUILayout.LabelField("Include your Unity version, the action, expected and actual behavior, reproduction steps and the revision in Changelog. Keep API keys and private assets out of reports. The button opens GitHub, where you review and submit the report.", body);
                if (GUILayout.Button("Open GitHub issue or suggestion")) Application.OpenURL("https://github.com/aluminumBath/unity-meshy-studio/issues/new");
            }
            EditorGUILayout.EndScrollView();
            if (GUILayout.Button("Close")) Close();
        }
    }
}
#endif
