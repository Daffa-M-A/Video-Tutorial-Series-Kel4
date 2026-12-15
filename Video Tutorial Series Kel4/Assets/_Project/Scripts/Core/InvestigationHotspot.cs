using System;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Interactive crime-scene hotspot for Act 2A Investigation.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class InvestigationHotspot : MonoBehaviour
    {
        [SerializeField] private string hotspotID;
        [SerializeField] private string clueIDToUnlock;
        [SerializeField] private string inspectLabelName;
        [SerializeField] private bool requiresMirrorMode;

        public string HotspotID => hotspotID;
        public string ClueIDToUnlock => clueIDToUnlock;
        public string InspectLabelName => inspectLabelName;
        public bool RequiresMirrorMode => requiresMirrorMode;

        public event Action<InvestigationHotspot> OnHotspotClicked;

        public void Configure(string id, string clueID, string vnLabel, bool mirrorOnly)
        {
            hotspotID = id;
            clueIDToUnlock = clueID;
            inspectLabelName = vnLabel;
            requiresMirrorMode = mirrorOnly;
        }

        private void Awake()
        {
            var btn = GetComponent<Button>();
            if (btn != null)
                btn.onClick.AddListener(() => OnHotspotClicked?.Invoke(this));
        }
    }
}
