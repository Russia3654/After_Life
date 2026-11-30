using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using AfterLife.Systems;

namespace AfterLife.UI
{
    /// <summary>
    /// The "soul eaten" screen of a final run: story lines over a dark panel, then a choice
    /// to try again, or to begin the whole game again when no try is left.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class SoulEatenScreen : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Tells when the soul is eaten.")]
        [SerializeField]
        private RunTries runTries;

        [Tooltip("The player's health, which knows what hit last.")]
        [SerializeField]
        private Health playerHealth;

        [Tooltip("Loads the menu or a new game.")]
        [SerializeField]
        private GameManager gameManager;

        [Tooltip("Text that shows one line at a time.")]
        [SerializeField]
        private TMP_Text lineText;

        [Tooltip("Parent of the two buttons.")]
        [SerializeField]
        private GameObject buttons;

        [Tooltip("Tries again, or begins again after the last try.")]
        [SerializeField]
        private Button retryButton;

        [Tooltip("Text on the retry button.")]
        [SerializeField]
        private TMP_Text retryLabel;

        [Tooltip("Returns to the main menu.")]
        [SerializeField]
        private Button menuButton;

        [Header("Words")]
        [Tooltip("Lines shown one after another. The last one stays.")]
        [SerializeField, TextArea]
        private string[] lines =
        {
            "It was faster than you.",
            "One by one, the pictures go dark.",
            "A school gate. A voice. Then nothing.",
            "Somewhere, a machine holds a single note."
        };

        [SerializeField]
        private string retryText = "Try again";

        [SerializeField]
        private string restartText = "Begin again";

        [Header("Timing")]
        [Tooltip("Seconds one fade takes.")]
        [SerializeField, Min(0.01f)]
        private float fadeDuration = 0.8f;

        [Tooltip("Seconds a line stays fully visible.")]
        [SerializeField, Min(0f)]
        private float holdDuration = 1.6f;

        private CanvasGroup panel;
        private CanvasGroup lineGroup;
        private InputAction skipAction;
        private bool isFinal;

        private string[] story;

        /// <summary>Builds the skip input and hides the screen.</summary>
        private void Awake()
        {
            panel = GetComponent<CanvasGroup>();
            lineGroup = lineText.gameObject.AddComponent<CanvasGroup>();

            skipAction = new InputAction("Skip", InputActionType.Button);
            skipAction.AddBinding("<Keyboard>/space");
            skipAction.AddBinding("<Keyboard>/enter");
            skipAction.AddBinding("<Gamepad>/buttonSouth");
            skipAction.performed += OnSkip;

            Hide();
        }

        /// <summary>Starts listening.</summary>
        private void OnEnable()
        {
            runTries.SoulEaten += Play;
            retryButton.onClick.AddListener(OnRetry);
            menuButton.onClick.AddListener(OnMenu);
        }

        /// <summary>Stops listening and unfreezes the game if the screen was still up.</summary>
        private void OnDisable()
        {
            runTries.SoulEaten -= Play;
            retryButton.onClick.RemoveListener(OnRetry);
            menuButton.onClick.RemoveListener(OnMenu);
            skipAction.Disable();

            if (panel.blocksRaycasts)
            {
                Time.timeScale = 1f;
            }
        }

        /// <summary>Releases the input action.</summary>
        private void OnDestroy()
        {
            skipAction.Dispose();
        }

        /// <summary>Freezes the game and starts the lines.</summary>
        /// <param name="final">True when no try is left.</param>
        private void Play(bool final)
        {
            isFinal = final;
            string[] own = playerHealth.LastDeathLines;
            story = own != null && own.Length > 0 ? own : lines;
            Time.timeScale = 0f;
            panel.blocksRaycasts = true;
            skipAction.Enable();
            StartCoroutine(Tell());
        }

        /// <summary>Jumps straight to the last line and the buttons.</summary>
        /// <param name="context">The input that asked to skip.</param>
        private void OnSkip(InputAction.CallbackContext context)
        {
            skipAction.Disable();
            StopAllCoroutines();
            panel.alpha = 1f;
            lineText.text = story[story.Length - 1];
            lineGroup.alpha = 1f;
            StartCoroutine(OfferChoice());
        }

        /// <summary>Fades in the panel, then each line.</summary>
        private IEnumerator Tell()
        {
            yield return Fade(panel, 1f);

            for (int i = 0; i < story.Length; i++)
            {
                lineText.text = story[i];
                yield return Fade(lineGroup, 1f);
                yield return new WaitForSecondsRealtime(holdDuration);

                if (i < story.Length - 1)
                {
                    yield return Fade(lineGroup, 0f);
                }
            }

            yield return OfferChoice();
        }

        /// <summary>Shows the buttons.</summary>
        private IEnumerator OfferChoice()
        {
            skipAction.Disable();

            // One frame's pause, so the key that skipped cannot also press a button.
            yield return null;

            retryLabel.text = isFinal ? restartText : retryText;
            buttons.SetActive(true);
            panel.interactable = true;
            retryButton.Select();
        }

        /// <summary>Returns to the checkpoint, or begins a new game after the last try.</summary>
        private void OnRetry()
        {
            panel.interactable = false;

            if (isFinal)
            {
                gameManager.NewGame();
                return;
            }

            panel.blocksRaycasts = false;
            Time.timeScale = 1f;
            StartCoroutine(Close());
        }

        /// <summary>Leaves for the main menu. The game stays frozen until the scene unloads.</summary>
        private void OnMenu()
        {
            panel.interactable = false;
            gameManager.ReturnToMenu();
        }

        /// <summary>Fades the screen away while the player respawns.</summary>
        private IEnumerator Close()
        {
            yield return Fade(panel, 0f);
            Hide();
        }

        /// <summary>Makes the screen invisible and unclickable.</summary>
        private void Hide()
        {
            panel.alpha = 0f;
            panel.interactable = false;
            panel.blocksRaycasts = false;
            lineGroup.alpha = 0f;
            buttons.SetActive(false);
        }

        /// <summary>Fades a group while the game is frozen.</summary>
        /// <param name="group">What to fade.</param>
        /// <param name="target">The final alpha.</param>
        private IEnumerator Fade(CanvasGroup group, float target)
        {
            float start = group.alpha;

            for (float time = 0f; time < fadeDuration; time += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(start, target, time / fadeDuration);
                yield return null;
            }

            group.alpha = target;
        }
    }
}