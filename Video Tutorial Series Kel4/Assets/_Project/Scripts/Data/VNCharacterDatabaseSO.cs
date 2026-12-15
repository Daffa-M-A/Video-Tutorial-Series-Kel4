using System;
using System.Collections.Generic;
using UnityEngine;

namespace HouseOfSecret
{
    [Serializable]
    public class CharacterExpressionEntry
    {
        public string expressionKey; // e.g., neutral, suspicious, shocked, smirk, dying
        public Sprite sprite;
    }

    [Serializable]
    public class CharacterDefinition
    {
        public string characterID;   // e.g., johan, nora, voss, narrator
        public string displayName;   // e.g., "Madame Elise Voss"
        public Color nameColor = new Color(0.918f, 0.886f, 0.827f, 1f); // #EAE2D3 Gilded Ivory
        public List<CharacterExpressionEntry> expressions = new List<CharacterExpressionEntry>();

        public Sprite GetExpressionSprite(string key)
        {
            if (expressions == null || expressions.Count == 0) return null;
            string lookup = string.IsNullOrWhiteSpace(key) ? "neutral" : key.Trim();

            foreach (var entry in expressions)
            {
                if (string.Equals(entry.expressionKey, lookup, StringComparison.OrdinalIgnoreCase))
                    return entry.sprite;
            }
            return expressions[0].sprite;
        }

        public bool HasExpression(string key)
        {
            if (expressions == null) return false;
            foreach (var entry in expressions)
            {
                if (string.Equals(entry.expressionKey, key, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }

    [CreateAssetMenu(fileName = "VNCharacterDatabase", menuName = "HouseOfSecret/VN Character Database")]
    public class VNCharacterDatabaseSO : ScriptableObject
    {
        public List<CharacterDefinition> characters = new List<CharacterDefinition>();

        public CharacterDefinition GetCharacter(string characterID)
        {
            if (string.IsNullOrWhiteSpace(characterID)) return null;
            string lookup = characterID.Trim();
            foreach (var c in characters)
            {
                if (string.Equals(c.characterID, lookup, StringComparison.OrdinalIgnoreCase))
                    return c;
            }
            return null;
        }

        public bool HasCharacter(string characterID) => GetCharacter(characterID) != null;

        public Sprite GetSprite(string characterID, string expressionKey)
        {
            var c = GetCharacter(characterID);
            return c != null ? c.GetExpressionSprite(expressionKey) : null;
        }
    }
}
