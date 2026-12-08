using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using AfterLife.Dimensions;
using AfterLife.Interactables;
using AfterLife.Player;
using AfterLife.Systems;

namespace AfterLife.UI
{
    /// <summary>Press E at the bed: he returns to his body and one of three endings plays.</summary>
    public class BedEnding : Interactable
    {
        [Header("Pictures")]
        [SerializeField] private Sprite wakePicture;
        [SerializeField] private Sprite ringPicture;
        [SerializeField] private Sprite letGoPicture;
        [SerializeField] private TMP_FontAsset font;

        [Header("Rules")]
        [Tooltip("Orbs needed to wake up.")]
        [SerializeField, Min(0)] private int wakeOrbs = 15;
        [SerializeField, Min(0.01f)] private float fadeDuration = 1f;
        [SerializeField, Min(0f)] private float holdDuration = 2.6f;

        [Header("Text")]
        [SerializeField, TextArea] private string[] memoryLines =
        {
            "A chair beside the bed. A small backpack.",
            "\"You were meant to pick me up.\"",
            "A hand you have held for five years.",
            "\"Come back. Please.\""
        };
        [SerializeField, TextArea] private string[] wakeLines =
        {
            "Light. A ceiling. A hand in yours.",
            "\"You're late,\" says a small voice.",
            "Both of them waited.",
            "You are awake."
        };
        [SerializeField, TextArea] private string[] ringLines =
        {
            "You remember everything.",
            "Even the little box that fell into the dark.",
            "\"I was going to ask you.\"",
            "\"Yes.\""
        };
        [SerializeField, TextArea] private string[] letGoLines =
        {
            "The voices stay far behind you.",
            "You are so tired.",
            "The light is warm.",
            "You let go."
        };

        private InputAction continueAction;
        private CanvasGroup screen;
        private CanvasGroup pictureGroup;
        private CanvasGroup labelGroup;
        private Image picture;
        private TMP_Text label;
        private bool hasStarted;

        /// <summary>Creates the key used to skip lines and leave.</summary>
        private void Awake()
        {
            continueAction = new InputAction("Continue", InputActionType.Button);
            continueAction.AddBinding("<Keyboard>/space");
            continueAction.AddBinding("<Keyboard>/enter");
            continueAction.AddBinding("<Gamepad>/buttonSouth");
        }

        /// <summary>Releases the input action.</summary>
        private void OnDestroy()
        {
            continueAction.Dispose();
        }

        /// <summary>Starts the ending once.</summary>
        public override void Interact()
        {
            if (hasStarted)
            {
                return;
            }

            hasStarted = true;
            ReportUse();
            StartCoroutine(Tell());
        }

        /// <summary>Shows the memory, then the ending picture, then returns to the menu.</summary>
        private IEnumerator Tell()
        {
            StopPlayer();
            BuildScreen();
            continueAction.Enable();

            OrbCounter orbs = FindAnyObjectByType<OrbCounter>();
            bool hasAll = orbs.Count >= orbs.Total && orbs.HasRing;
            bool wakes = orbs.Count >= wakeOrbs;
            Sprite sprite = hasAll ? ringPicture : wakes ? wakePicture : letGoPicture;
            string[] lines = hasAll ? ringLines : wakes ? wakeLines : letGoLines;

            yield return Fade(screen, 1f);
            yield return ShowLines(memoryLines);
            picture.sprite = sprite;
            yield return Fade(pictureGroup, 1f);
            yield return ShowLines(lines);

            label.text = "Press Space";
            yield return Fade(labelGroup, 1f);
            yield return new WaitUntil(() => continueAction.WasPressedThisFrame());

            SaveSystem.Delete();
            Time.timeScale = 1f;
            FindAnyObjectByType<GameManager>().ReturnToMenu();
        }

        /// <summary>Freezes the game and turns the controls off.</summary>
        private void StopPlayer()
        {
            Time.timeScale = 0f;
            FindAnyObjectByType<PlayerController>().enabled = false;
            FindAnyObjectByType<PlayerInteractor>().enabled = false;
            FindAnyObjectByType<DimensionManager>().enabled = false;
            PauseMenu pause = FindAnyObjectByType<PauseMenu>();

            if (pause != null)
            {
                pause.enabled = false;
            }
        }

        /// <summary>Shows each line in turn. Space jumps to the next one.</summary>
        /// <param name="lines">The lines to show.</param>
        private IEnumerator ShowLines(string[] lines)
        {
            foreach (string line in lines)
            {
                label.text = line;
                yield return Fade(labelGroup, 1f);

                for (float time = 0f; time < holdDuration && !continueAction.WasPressedThisFrame(); time += Time.unscaledDeltaTime)
                {
                    yield return null;
                }

                yield return Fade(labelGroup, 0f);
            }
        }

        /// <summary>Builds a full-screen black canvas with a picture and a text strip.</summary>
        private void BuildScreen()
        {
            GameObject root = new GameObject("EndingCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            screen = root.GetComponent<CanvasGroup>();
            screen.alpha = 0f;

            AddChild<Image>(root.transform, 1f).color = Color.black;
            picture = AddChild<Image>(root.transform, 1f);
            picture.preserveAspect = true;
            pictureGroup = picture.gameObject.AddComponent<CanvasGroup>();
            pictureGroup.alpha = 0f;
            AddChild<Image>(root.transform, 0.18f).color = new Color(0f, 0f, 0f, 0.65f);

            label = AddChild<TextMeshProUGUI>(root.transform, 0.18f);
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 48f;

            if (font != null)
            {
                label.font = font;
            }

            labelGroup = label.gameObject.AddComponent<CanvasGroup>();
            labelGroup.alpha = 0f;
        }

        /// <summary>Adds a UI element across the screen width, from the bottom up to a height.</summary>
        /// <param name="parent">The canvas.</param>
        /// <param name="height">Part of the screen height, 0 to 1.</param>
        private static T AddChild<T>(Transform parent, float height) where T : Component
        {
            GameObject child = new GameObject(typeof(T).Name, typeof(RectTransform));
            RectTransform rect = (RectTransform)child.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, height);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return child.AddComponent<T>();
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