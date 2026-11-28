using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using AfterLife.Dimensions;
using AfterLife.Interactables;
using AfterLife.Player;

namespace AfterLife.UI
{
    /// <summary>Freezes the game and tells a memory as fading lines.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class MemoryDisplay : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Text that shows one line at a time.")]
        [SerializeField]
        private TMP_Text lineText;

        [Header("Timing")]
        [Tooltip("Seconds one fade takes.")]
        [SerializeField, Min(0.01f)]
        private float fadeDuration = 0.8f;

        [Tooltip("Seconds a line stays fully visible.")]
        [SerializeField, Min(0f)]
        private float holdDuration = 2.2f;

        private CanvasGroup panel;
        private CanvasGroup lineGroup;
        private InputAction skipAction;
        private Behaviour[] controls;

        /// <summary>Hides the panel and creates the skip input.</summary>
        private void Awake()
        {
            panel = GetComponent<CanvasGroup>();
            panel.alpha = 0f;
            panel.blocksRaycasts = false;
            lineGroup = lineText.gameObject.AddComponent<CanvasGroup>();
            lineGroup.alpha = 0f;

            skipAction = new InputAction("Skip", InputActionType.Button);
            skipAction.AddBinding("<Keyboard>/space");
            skipAction.AddBinding("<Keyboard>/enter");
            skipAction.AddBinding("<Gamepad>/buttonSouth");
            skipAction.performed += OnSkip;
        }

        /// <summary>Starts listening for memories.</summary>
        private void OnEnable()
        {
            MemorySpot.Entered += Play;
        }

        /// <summary>Finds the player controls to switch off during a memory.</summary>
        private void Start()
        {
            controls = new Behaviour[]
            {
                FindAnyObjectByType<PlayerController>(),
                FindAnyObjectByType<PlayerInteractor>(),
                FindAnyObjectByType<DimensionManager>()
            };
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            MemorySpot.Entered -= Play;
            skipAction.Disable();
        }

        /// <summary>Freezes the game and begins a memory.</summary>
        /// <param name="lines">Lines shown in order.</param>
        private void Play(string[] lines)
        {
            Time.timeScale = 0f;
            SetControls(false);
            skipAction.Enable();
            StartCoroutine(Tell(lines));
        }

        /// <summary>Ends the memory early.</summary>
        /// <param name="context">The input that triggered the skip.</param>
        private void OnSkip(InputAction.CallbackContext context)
        {
            skipAction.Disable();
            StopAllCoroutines();
            StartCoroutine(Close());
        }

        /// <summary>Shows each line in turn, then closes.</summary>
        /// <param name="lines">Lines shown in order.</param>
        private IEnumerator Tell(string[] lines)
        {
            yield return Fade(panel, 1f);

            foreach (string line in lines)
            {
                lineText.text = line;
                yield return Fade(lineGroup, 1f);
                yield return new WaitForSecondsRealtime(holdDuration);
                yield return Fade(lineGroup, 0f);
            }

            skipAction.Disable();
            yield return Close();
        }

        /// <summary>Clears the screen and gives control back.</summary>
        private IEnumerator Close()
        {
            yield return Fade(panel, 0f);
            lineGroup.alpha = 0f;
            Time.timeScale = 1f;
            SetControls(true);
        }

        /// <summary>Switches the player controls on or off.</summary>
        /// <param name="isOn">True to allow control.</param>
        private void SetControls(bool isOn)
        {
            foreach (Behaviour control in controls)
            {
                control.enabled = isOn;
            }
        }

        /// <summary>Blends a group to the target opacity while the game is frozen.</summary>
        /// <param name="group">What to fade.</param>
        /// <param name="target">Final opacity, 0 to 1.</param>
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