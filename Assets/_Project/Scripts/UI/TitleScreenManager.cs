using System.Collections;
using DiabloLike.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiabloLike.UI
{
    public class TitleScreenManager : MonoBehaviour
    {
        [Header("Press Start Menu")]
        [SerializeField] private CanvasGroup pressStartMenuCanvasGroup;
        [SerializeField] private float fadeTime = 1f;

        [Header("Character Menu")]
        [SerializeField] private CanvasGroup characterMenuCanvasGroup;
        [SerializeField] private GameObject[] characterMenuButtons;

        private bool hasStarted;

        // PRESS START MENU
        public void StartGame()
        {
            if (hasStarted) return;

            if (!NetworkManager.Singleton.StartHost())
            {
                Debug.LogError("Failed to start network host.", this);
                return;
            }

            hasStarted = true;
            SetInput(pressStartMenuCanvasGroup, false);
            StartCoroutine(Fade(pressStartMenuCanvasGroup, 0f));
            ShowCharacterMenu();
        }

        // CHARACTER MENU
        public void StartNewGame() => WorldSaveGameManager.Instance.StartNewGame();

        private void ShowCharacterMenu()
        {
            foreach (GameObject button in characterMenuButtons)
            {
                if (button != null) button.SetActive(true);
            }

            SetInput(characterMenuCanvasGroup, true);
            StartCoroutine(Fade(characterMenuCanvasGroup, 1f));

            if (characterMenuButtons.Length > 0)
                EventSystem.current.SetSelectedGameObject(characterMenuButtons[0]);
        }

        private static void SetInput(CanvasGroup group, bool enabled)
        {
            group.interactable = enabled;
            group.blocksRaycasts = enabled;
        }

        private IEnumerator Fade(CanvasGroup group, float targetAlpha)
        {
            float startAlpha = group.alpha;

            for (float elapsed = 0f; elapsed < fadeTime; elapsed += Time.deltaTime)
            {
                group.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeTime);
                yield return null;
            }

            group.alpha = targetAlpha;
        }
    }
}
