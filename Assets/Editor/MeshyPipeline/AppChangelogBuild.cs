#if UNITY_EDITOR
using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace UnityMeshyStudio.Editor
{
    // Runs in the Editor/build process only. Players read the bundled asset offline.
    public sealed class AppChangelogBuild : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;
        public void OnPreprocessBuild(BuildReport report) => Generate();

        [MenuItem("Tools/Meshy/Refresh Changelog")]
        public static void Generate()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string asset = "Assets/Editor/MeshyPipeline/Resources/Meshy/AppChangelog.json";
            string output = Path.Combine(Application.dataPath, asset.Substring("Assets/".Length));
            try
            {
                // Imported tools must not display the host game's private Git history.
                string actualRoot = Git(root, "rev-parse --show-toplevel");
                string origin = Git(root, "remote get-url origin").Replace('\\', '/').TrimEnd('/');
                if (!string.Equals(Path.GetFullPath(actualRoot), root, StringComparison.OrdinalIgnoreCase)
                    || !(origin.EndsWith("aluminumBath/unity-meshy-studio.git", StringComparison.OrdinalIgnoreCase)
                        || origin.EndsWith("aluminumBath/unity-meshy-studio", StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("This is not the app's source checkout.");
                string[] rows = Git(root, "log -30 --date-order --format=%H%x09%cI%x09%s").Split('\n');
                var entries = new System.Collections.Generic.List<Entry>();
                foreach (string row in rows)
                {
                    string[] fields = row.TrimEnd('\r').Split(new[] { '\t' }, 3);
                    if (fields.Length != 3) continue;
                    entries.Add(new Entry { sha = fields[0], date = fields[1], subject = fields[2].Replace("[skip ci]", "").Trim() });
                }
                var history = new History
                {
                    schemaVersion = 1, repository = "aluminumBath/unity-meshy-studio",
                    sourceRevision = Git(root, "rev-parse HEAD"), historyKind = "git",
                    historyLimited = Git(root, "rev-parse --is-shallow-repository") == "true", entries = entries.ToArray()
                };
                Directory.CreateDirectory(Path.GetDirectoryName(output));
                File.WriteAllText(output, JsonUtility.ToJson(history, true) + "\n");
                AssetDatabase.ImportAsset(asset, ImportAssetOptions.ForceUpdate);
            }
            catch (Exception error)
            {
                History fallback = null;
                if (File.Exists(output))
                    try { fallback = JsonUtility.FromJson<History>(File.ReadAllText(output)); } catch { }
                if (fallback == null || fallback.schemaVersion != 1 || fallback.repository != "aluminumBath/unity-meshy-studio" || fallback.entries == null)
                    throw new BuildFailedException("No valid app changelog is available. Restore the bundled snapshot or generate from the source checkout.");
                fallback.historyKind = "snapshot";
                File.WriteAllText(output, JsonUtility.ToJson(fallback, true) + "\n");
                AssetDatabase.ImportAsset(asset, ImportAssetOptions.ForceUpdate);
                UnityEngine.Debug.LogWarning("App changelog: keeping bundled history through " + fallback.sourceRevision + ". " + error.Message);
            }
        }

        private static string Git(string root, string arguments)
        {
            using (var process = new Process())
            {
                process.StartInfo = new ProcessStartInfo("git", arguments)
                {
                    WorkingDirectory = root, UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardOutput = true, RedirectStandardError = true
                };
                process.Start();
                var output = process.StandardOutput.ReadToEndAsync();
                var error = process.StandardError.ReadToEndAsync();
                if (!process.WaitForExit(10000)) { process.Kill(); throw new InvalidOperationException("Git history timed out."); }
                if (process.ExitCode != 0) throw new InvalidOperationException("Git history unavailable.");
                return output.GetAwaiter().GetResult().Trim();
            }
        }

        [Serializable] private sealed class History
        {
            public int schemaVersion; public string repository; public string sourceRevision;
            public string historyKind; public bool historyLimited; public Entry[] entries;
        }
        [Serializable] private sealed class Entry { public string sha; public string date; public string subject; }
    }
}
#endif
