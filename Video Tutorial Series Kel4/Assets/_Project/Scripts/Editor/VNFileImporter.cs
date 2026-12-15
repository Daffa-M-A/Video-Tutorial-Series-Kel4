using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace HouseOfSecret.Editor
{
    /// <summary>
    /// Allows Unity to import .vn Ren'Py-style script files directly as TextAssets.
    /// </summary>
    [ScriptedImporter(1, "vn")]
    public class VNFileImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            string text = File.ReadAllText(ctx.assetPath);
            var textAsset = new TextAsset(text);
            ctx.AddObjectToAsset("main", textAsset);
            ctx.SetMainObject(textAsset);
        }
    }
}
