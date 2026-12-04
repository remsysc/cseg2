using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Clearance.Runtime
{
    public sealed class TitleScreenController : MonoBehaviour
    {
        private const string SaveFileName = "clearance_run.json";

        [SerializeField] private UnityEngine.UI.Button newRunButton;
        [SerializeField] private UnityEngine.UI.Button continueButton;
        [SerializeField] private UnityEngine.UI.Button quitButton;
        [SerializeField] private RectTransform pointerRect;
        [SerializeField] private TMP_Text statusNoteText;

        private int selectedIndex;
        private bool hasSaveFile;
        private UnityEngine.UI.Button[] menuButtons;

        private void Awake()
        {
            menuButtons = new[] { newRunButton, continueButton, quitButton };
            hasSaveFile = File.Exists(Path.Combine(Application.persistentDataPath, SaveFileName));
        }

        private void OnEnable()
        {
            if (newRunButton != null)
            {
                newRunButton.onClick.AddListener(StartNewRun);
            }

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(ContinueRun);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            if (continueButton != null)
            {
                continueButton.interactable = hasSaveFile;
            }

            if (statusNoteText != null)
            {
                statusNoteText.text = hasSaveFile
                    ? "Checkpoint found · San Isidro National High School"
                    : "Signal No. 1 · Gate locks at 12:00 PM · [W/S] Navigate  [Enter/E] Select";
            }

            selectedIndex = 0;
            UpdatePointerPosition();
        }

        private void OnDisable()
        {
            if (newRunButton != null)
            {
                newRunButton.onClick.RemoveListener(StartNewRun);
            }

            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(ContinueRun);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(QuitGame);
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            {
                StepSelection(-1);
            }
            else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                StepSelection(1);
            }
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
            {
                ActivateCurrent();
            }

            if (pointerRect != null)
            {
                float pulse = Mathf.Sin(Time.unscaledTime * 5f) * 2.5f;
                Vector2 basePos = GetTargetPointerPosition();
                pointerRect.anchoredPosition = basePos + new Vector2(pulse, 0f);
            }
        }

        public void Configure(
            UnityEngine.UI.Button newRun,
            UnityEngine.UI.Button cont,
            UnityEngine.UI.Button quit,
            RectTransform pointer,
            TMP_Text statusNote)
        {
            newRunButton = newRun;
            continueButton = cont;
            quitButton = quit;
            pointerRect = pointer;
            statusNoteText = statusNote;
            menuButtons = new[] { newRunButton, continueButton, quitButton };
        }

        public void StartNewRun()
        {
            if (Application.CanStreamedLevelBeLoaded("House"))
            {
                SceneManager.LoadScene("House");
            }
        }

        public void ContinueRun()
        {
            if (!hasSaveFile)
            {
                return;
            }

            if (Application.CanStreamedLevelBeLoaded("House"))
            {
                SceneManager.LoadScene("House");
            }
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void StepSelection(int delta)
        {
            if (menuButtons == null || menuButtons.Length == 0)
            {
                return;
            }

            int next = selectedIndex;
            for (int attempts = 0; attempts < menuButtons.Length; attempts++)
            {
                next = (next + delta) % menuButtons.Length;
                if (next < 0)
                {
                    next += menuButtons.Length;
                }

                if (menuButtons[next] != null && menuButtons[next].interactable)
                {
                    selectedIndex = next;
                    UpdatePointerPosition();
                    return;
                }
            }
        }

        private void ActivateCurrent()
        {
            if (menuButtons == null || selectedIndex < 0 || selectedIndex >= menuButtons.Length)
            {
                return;
            }

            UnityEngine.UI.Button target = menuButtons[selectedIndex];
            if (target != null && target.interactable)
            {
                target.onClick.Invoke();
            }
        }

        private void UpdatePointerPosition()
        {
            if (pointerRect != null)
            {
                pointerRect.anchoredPosition = GetTargetPointerPosition();
            }
        }

        private Vector2 GetTargetPointerPosition()
        {
            if (menuButtons == null || selectedIndex < 0 || selectedIndex >= menuButtons.Length)
            {
                return Vector2.zero;
            }

            UnityEngine.UI.Button target = menuButtons[selectedIndex];
            if (target == null)
            {
                return Vector2.zero;
            }

            RectTransform buttonRect = target.GetComponent<RectTransform>();
            return new Vector2(buttonRect.anchoredPosition.x - (buttonRect.sizeDelta.x * 0.5f) - 12f, buttonRect.anchoredPosition.y);
        }
    }
}
