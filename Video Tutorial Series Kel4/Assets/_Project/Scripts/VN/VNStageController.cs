using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfSecret
{
    /// <summary>
    /// Ren'Py-style Stage Controller: handles `scene`, `show`, and `hide` commands
    /// with background cross-fade and non-duplicating character stage slots.
    /// </summary>
    public class VNStageController : MonoBehaviour
    {
        [Header("Databases")]
        [SerializeField] private VNCharacterDatabaseSO characterDatabase;
        [SerializeField] private VNBackgroundDatabaseSO backgroundDatabase;

        [Header("Background Layer")]
        [SerializeField] private Image backgroundPrimary;
        [SerializeField] private Image backgroundOverlay;
        [SerializeField] private float sceneFadeDuration = 0.35f;

        [Header("Character Stage Container")]
        [SerializeField] private RectTransform characterStageParent;
        [SerializeField] private Vector2 characterPortraitSize = new Vector2(720f, 960f);
        [SerializeField] private float characterBaseY = -80f;

        private readonly Dictionary<string, CharacterExpressionController> _activeCharacters =
            new Dictionary<string, CharacterExpressionController>(StringComparer.OrdinalIgnoreCase);

        public VNCharacterDatabaseSO CharacterDatabase => characterDatabase;
        public VNBackgroundDatabaseSO BackgroundDatabase => backgroundDatabase;

        public void ConfigureReferences(
            VNCharacterDatabaseSO charDb,
            VNBackgroundDatabaseSO bgDb,
            Image bgPrimary,
            Image bgOverlay,
            RectTransform stageParent)
        {
            characterDatabase = charDb;
            backgroundDatabase = bgDb;
            backgroundPrimary = bgPrimary;
            backgroundOverlay = bgOverlay;
            characterStageParent = stageParent;
        }

        /// <summary>
        /// Ren'Py `scene <bgID> [with <transition>]`:
        /// switches background and automatically clears all currently shown characters.
        /// </summary>
        public IEnumerator ExecuteScene(string bgID, VNTransitionType transition)
        {
            ClearAllCharactersImmediate();

            Sprite targetSprite = backgroundDatabase != null ? backgroundDatabase.GetBackground(bgID) : null;
            if (backgroundPrimary == null)
                yield break;

            if (transition == VNTransitionType.None || backgroundOverlay == null)
            {
                backgroundPrimary.sprite = targetSprite;
                backgroundPrimary.color = targetSprite != null ? Color.white : new Color(0.07f, 0.08f, 0.09f, 1f);
                yield break;
            }

            backgroundOverlay.sprite = targetSprite;
            backgroundOverlay.color = new Color(1f, 1f, 1f, 0f);
            backgroundOverlay.enabled = true;

            float elapsed = 0f;
            while (elapsed < sceneFadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / sceneFadeDuration);
                backgroundOverlay.color = new Color(1f, 1f, 1f, t);
                yield return null;
            }

            backgroundPrimary.sprite = targetSprite;
            backgroundPrimary.color = Color.white;
            backgroundOverlay.enabled = false;
        }

        /// <summary>
        /// Ren'Py `show <charID> <expression> [at <position>] [with <transition>]`:
        /// spawns character if absent, or cross-fades expression/position if already on stage.
        /// </summary>
        public IEnumerator ExecuteShow(ShowCharacterCommand cmd)
        {
            if (characterDatabase == null || characterStageParent == null)
                yield break;

            Sprite sprite = characterDatabase.GetSprite(cmd.CharacterID, cmd.Expression);
            Vector2 pos = GetStageAnchoredPosition(cmd.Position);

            if (_activeCharacters.TryGetValue(cmd.CharacterID, out var existing))
            {
                if (cmd.HasExplicitPosition)
                    existing.MoveTo(pos);

                existing.SetExpression(sprite, cmd.Expression, cmd.Transition);
                yield break;
            }

            var go = new GameObject($"Char_{cmd.CharacterID}", typeof(RectTransform));
            go.transform.SetParent(characterStageParent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = characterPortraitSize;

            var controller = go.AddComponent<CharacterExpressionController>();
            controller.Initialize(cmd.CharacterID, sprite, cmd.Expression, pos);
            _activeCharacters[cmd.CharacterID] = controller;

            yield return controller.FadeIn(cmd.Transition);

            if (cmd.Transition == VNTransitionType.Shake)
                controller.TriggerMicroShake();
        }

        /// <summary>
        /// Ren'Py `hide <charID> [with <transition>]`.
        /// </summary>
        public IEnumerator ExecuteHide(string charID, VNTransitionType transition)
        {
            if (!_activeCharacters.TryGetValue(charID, out var controller))
                yield break;

            _activeCharacters.Remove(charID);
            yield return controller.FadeOut(transition);
            if (controller != null)
                Destroy(controller.gameObject);
        }

        public void TriggerCharacterShake(string charID = null)
        {
            if (!string.IsNullOrEmpty(charID) && _activeCharacters.TryGetValue(charID, out var target))
            {
                target.TriggerMicroShake();
                return;
            }

            foreach (var kvp in _activeCharacters)
                kvp.Value.TriggerMicroShake();
        }

        public void ClearAllCharactersImmediate()
        {
            foreach (var kvp in _activeCharacters)
            {
                if (kvp.Value != null)
                    Destroy(kvp.Value.gameObject);
            }
            _activeCharacters.Clear();
        }

        public bool IsCharacterVisible(string charID) => _activeCharacters.ContainsKey(charID);

        private Vector2 GetStageAnchoredPosition(StagePosition position)
        {
            switch (position)
            {
                case StagePosition.FarLeft: return new Vector2(-620f, characterBaseY);
                case StagePosition.Left: return new Vector2(-420f, characterBaseY);
                case StagePosition.Right: return new Vector2(420f, characterBaseY);
                case StagePosition.FarRight: return new Vector2(620f, characterBaseY);
                default: return new Vector2(0f, characterBaseY);
            }
        }
    }
}
