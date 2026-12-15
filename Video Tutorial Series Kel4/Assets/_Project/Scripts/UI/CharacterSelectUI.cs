using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Controls the Character Select screen (Johan left, Nora right).
    /// Hover highlights border in Candle Amber (#D99B52); click locks route and loads Ballroom_Main.
    /// </summary>
    public class CharacterSelectUI : MonoBehaviour
    {
        [Header("Buttons & Highlight Borders")]
        [SerializeField] private Button johanButton;
        [SerializeField] private Image johanBorder;
        [SerializeField] private Button noraButton;
        [SerializeField] private Image noraBorder;

        [Header("Navigation")]
        [SerializeField] private string ballroomSceneName = "Ballroom_Main";

        [Header("Palette")]
        [SerializeField] private Color idleBorderColor = new Color(0.361f, 0.435f, 0.494f, 0.7f); // #5C6F7E Silver Mirror
        [SerializeField] private Color hoverBorderColor = new Color(0.851f, 0.608f, 0.322f, 1f);  // #D99B52 Candle Amber

        public void ConfigureReferences(Button johanBtn, Image johanBdr, Button noraBtn, Image noraBdr)
        {
            johanButton = johanBtn;
            johanBorder = johanBdr;
            noraButton = noraBtn;
            noraBorder = noraBdr;
            BindUI();
        }

        private void Start()
        {
            BindUI();
        }

        private void BindUI()
        {
            if (johanBorder != null) johanBorder.color = idleBorderColor;
            if (noraBorder != null) noraBorder.color = idleBorderColor;

            if (johanButton != null)
            {
                johanButton.onClick.RemoveAllListeners();
                johanButton.onClick.AddListener(() => SelectCharacter(PlayerRoute.Johan));
                AttachHoverEvents(johanButton.gameObject, johanBorder);
            }

            if (noraButton != null)
            {
                noraButton.onClick.RemoveAllListeners();
                noraButton.onClick.AddListener(() => SelectCharacter(PlayerRoute.Nora));
                AttachHoverEvents(noraButton.gameObject, noraBorder);
            }
        }

        private void AttachHoverEvents(GameObject target, Image border)
        {
            if (target == null || border == null) return;

            var trigger = target.GetComponent<EventTrigger>();
            if (trigger == null) trigger = target.AddComponent<EventTrigger>();
            trigger.triggers.Clear();

            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ => border.color = hoverBorderColor);
            trigger.triggers.Add(enter);

            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => border.color = idleBorderColor);
            trigger.triggers.Add(exit);
        }

        public void SelectCharacter(PlayerRoute route)
        {
            var state = GameStateManager.EnsureInstance();
            state.ResetGame(route);

            var transitioner = SceneTransitioner.EnsureInstance();
            transitioner.LoadScene(ballroomSceneName);
        }
    }
}
