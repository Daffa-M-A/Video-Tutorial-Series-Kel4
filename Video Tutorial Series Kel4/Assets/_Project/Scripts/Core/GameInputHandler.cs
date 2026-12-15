using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseOfSecret
{
    /// <summary>
    /// Centralized input wrapper using Unity's New Input System.
    /// Covers all PRD shortcuts: Space/Enter, M (Mirror), H/ScrollUp (Backlog), Tab (CaseBoard), 1/2/3 (Choices).
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameInputHandler : MonoBehaviour
    {
        public static GameInputHandler Instance { get; private set; }

        public event Action OnAdvancePressed;
        public event Action OnMirrorTogglePressed;
        public event Action OnBacklogTogglePressed;
        public event Action OnCaseBoardTogglePressed;
        public event Action<int> OnChoiceNumberPressed; // 0-based index (0, 1, 2)

        public static GameInputHandler EnsureInstance()
        {
            if (Instance != null) return Instance;
            var existing = FindFirstObjectByType<GameInputHandler>();
            if (existing != null)
            {
                Instance = existing;
                return Instance;
            }
            var go = new GameObject("GameInputHandler");
            return go.AddComponent<GameInputHandler>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null)
            {
                if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
                    OnAdvancePressed?.Invoke();

                if (kb.mKey.wasPressedThisFrame)
                    OnMirrorTogglePressed?.Invoke();

                if (kb.hKey.wasPressedThisFrame)
                    OnBacklogTogglePressed?.Invoke();

                if (kb.tabKey.wasPressedThisFrame)
                    OnCaseBoardTogglePressed?.Invoke();

                if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame)
                    OnChoiceNumberPressed?.Invoke(0);
                else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame)
                    OnChoiceNumberPressed?.Invoke(1);
                else if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame)
                    OnChoiceNumberPressed?.Invoke(2);
            }

            if (mouse != null)
            {
                float scrollY = mouse.scroll.ReadValue().y;
                if (scrollY > 0.1f)
                    OnBacklogTogglePressed?.Invoke();
            }
        }
    }
}
