using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HouseOfSecret.Editor
{
    /// <summary>
    /// Validates all .vn scripts under Assets/_Project/Data/VNScripts for syntax,
    /// jump target integrity, and database references.
    /// </summary>
    public static class VNScriptValidator
    {
        [MenuItem("HouseOfSecret/Validate All .vn Scripts")]
        public static void ValidateAllScripts()
        {
            string scriptsDir = Path.Combine(Application.dataPath, "_Project/Data/VNScripts");
            if (!Directory.Exists(scriptsDir))
            {
                Debug.LogError($"[VNScriptValidator] Folder not found: {scriptsDir}");
                return;
            }

            string[] files = Directory.GetFiles(scriptsDir, "0*.vn");
            var inputs = new List<(string name, string content)>();
            foreach (string path in files)
            {
                inputs.Add((Path.GetFileName(path), File.ReadAllText(path)));
            }

            var parsed = RenpyScriptParser.ParseMultiple(inputs);
            var allErrors = new List<string>(parsed.Errors);

            var charDb = FindFirstAsset<VNCharacterDatabaseSO>();
            var bgDb = FindFirstAsset<VNBackgroundDatabaseSO>();

            var valErrors = RenpyScriptParser.Validate(
                parsed.Script,
                hasCharacter: charDb != null ? (id => charDb.HasCharacter(id)) : null,
                hasExpression: charDb != null ? ((id, expr) => { var c = charDb.GetCharacter(id); return c != null && c.HasExpression(expr); }) : null,
                hasBackground: bgDb != null ? (id => bgDb.HasBackground(id)) : null
            );
            allErrors.AddRange(valErrors);

            if (allErrors.Count == 0)
            {
                Debug.Log($"[VNScriptValidator] PASSED! Validated {files.Length} .vn scripts ({parsed.Script.Labels.Count} labels, {parsed.Script.Commands.Count} top-level commands) with 0 errors.");
            }
            else
            {
                foreach (string err in allErrors)
                    Debug.LogError($"[VNScriptValidator] {err}");
            }
        }

        private static T FindFirstAsset<T>() where T : Object
        {
            string[] guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}");
            if (guids.Length == 0) return null;
            return AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
    }
}
