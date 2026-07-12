using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// One-time setup helper: imports TextMeshPro's default font/material assets.
    /// The normal "Window > TextMeshPro > Import TMP Essential Resources" menu opens an
    /// interactive confirmation dialog that never completes in batch mode, so this finds
    /// the same .unitypackage inside the installed package's cache and imports it silently.
    /// </summary>
    public static class TmpEssentialsImporter
    {
        /// <summary>
        /// Run this WITHOUT -quit on the command line: ImportPackage is asynchronous,
        /// so this keeps the batch process alive (via the completion/failure callbacks
        /// below calling EditorApplication.Exit) until the import actually finishes.
        /// </summary>
        [MenuItem("Tools/Import TMP Essentials")]
        public static void Import()
        {
            var packagePath = FindEssentialResourcesPackage();
            if (packagePath == null)
            {
                Debug.LogError("TmpEssentialsImporter: could not find 'TMP Essential Resources.unitypackage' under Library/PackageCache.");
                EditorApplication.Exit(1);
                return;
            }

            AssetDatabase.importPackageCompleted += OnCompleted;
            AssetDatabase.importPackageFailed += OnFailed;
            AssetDatabase.importPackageCancelled += OnCancelled;

            Debug.Log("TmpEssentialsImporter: starting import of " + packagePath);
            AssetDatabase.ImportPackage(packagePath, interactive: false);
        }

        private static void OnCompleted(string packageName)
        {
            Debug.Log("TmpEssentialsImporter: import completed for " + packageName);
            AssetDatabase.Refresh();
            EditorApplication.Exit(0);
        }

        private static void OnFailed(string packageName, string errorMessage)
        {
            Debug.LogError($"TmpEssentialsImporter: import FAILED for {packageName}: {errorMessage}");
            EditorApplication.Exit(1);
        }

        private static void OnCancelled(string packageName)
        {
            Debug.LogError("TmpEssentialsImporter: import CANCELLED for " + packageName);
            EditorApplication.Exit(1);
        }

        private static string FindEssentialResourcesPackage()
        {
            const string packageCacheDir = "Library/PackageCache";
            if (!Directory.Exists(packageCacheDir)) return null;

            var matches = Directory.GetFiles(packageCacheDir, "TMP Essential Resources.unitypackage", SearchOption.AllDirectories);
            return matches.Length > 0 ? matches[0] : null;
        }
    }
}
