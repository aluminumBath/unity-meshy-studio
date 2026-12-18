using System;
using UnityEngine;

namespace UnityMeshyStudio.Editor
{
    [Serializable] public sealed class AppChangelogEntry
    {
        public string sha; public string date; public string subject;
    }
    [Serializable] public sealed class AppChangelogHistory
    {
        public int schemaVersion; public string repository; public string sourceRevision;
        public string historyKind; public bool historyLimited; public AppChangelogEntry[] entries;
    }
    public static class AppChangelog
    {
        public static AppChangelogHistory Load()
        {
            try
            {
                var asset = Resources.Load<TextAsset>("Meshy/AppChangelog");
                if (asset == null) return null;
                var data = JsonUtility.FromJson<AppChangelogHistory>(asset.text);
                return data != null && data.schemaVersion == 1 && data.repository == "aluminumBath/unity-meshy-studio" && data.entries != null ? data : null;
            }
            catch (Exception) { return null; }
        }
        public static string Short(string value) => string.IsNullOrEmpty(value) ? "unavailable" : value.Substring(0, Math.Min(12, value.Length));
        public static string Date(string value) => string.IsNullOrEmpty(value) ? "" : value.Substring(0, Math.Min(10, value.Length));
    }
}
