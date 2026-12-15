using System;
using System.Collections.Generic;
using UnityEngine;

namespace HouseOfSecret
{
    [Serializable]
    public class BackgroundDefinition
    {
        public string bgID; // e.g., ballroom_real, ballroom_mirror, black
        public Sprite sprite;
    }

    [CreateAssetMenu(fileName = "VNBackgroundDatabase", menuName = "HouseOfSecret/VN Background Database")]
    public class VNBackgroundDatabaseSO : ScriptableObject
    {
        public List<BackgroundDefinition> backgrounds = new List<BackgroundDefinition>();

        public Sprite GetBackground(string bgID)
        {
            if (string.IsNullOrWhiteSpace(bgID)) return null;
            string lookup = bgID.Trim();
            foreach (var bg in backgrounds)
            {
                if (string.Equals(bg.bgID, lookup, StringComparison.OrdinalIgnoreCase))
                    return bg.sprite;
            }
            return null;
        }

        public bool HasBackground(string bgID)
        {
            if (string.IsNullOrWhiteSpace(bgID)) return false;
            string lookup = bgID.Trim();
            foreach (var bg in backgrounds)
            {
                if (string.Equals(bg.bgID, lookup, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
