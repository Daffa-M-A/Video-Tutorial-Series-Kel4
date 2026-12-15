using UnityEngine;

namespace HouseOfSecret
{
    [CreateAssetMenu(fileName = "NewClue", menuName = "HouseOfSecret/Clue Data")]
    public class ClueDataSO : ScriptableObject
    {
        public string clueID;
        public string clueTitle;
        [TextArea(2, 5)]
        public string description;
        public Sprite icon;
    }
}
