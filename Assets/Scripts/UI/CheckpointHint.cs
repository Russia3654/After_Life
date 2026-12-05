using System.Collections;
using TMPro;
using UnityEngine;
using AfterLife.Interactables;

namespace AfterLife.UI
{
    /// <summary>Shows a tutorial line when the player reaches this checkpoint, then fades it out.</summary>
    [RequireComponent(typeof(Checkpoint))]
    public class CheckpointHint : MonoBehaviour
    {
        [Header("Hint")]
        [Tooltip("The screen text that shows hints.")]
        [SerializeField]
        private TMP_Text label;

        [Tooltip("Fades the fog and the text together.")]
        [SerializeField]
        private CanvasGroup group;

        [Tooltip("Shown after reaching this checkpoint.")]
        [SerializeField, TextArea]
        private string message;

        [Header("Timing")]
        [Tooltip("Seconds the hint stays fully visible.")]
        [SerializeField, Min(0f)]
        private float showDuration = 6f;

        [Tooltip("Seconds the hint takes to fade out.")]
        [SerializeField, Min(0.01f)]
        private float fadeDuration = 1f;

        private Checkpoint checkpoint;

        /// <summary>Finds the checkpoint on this object.</summary>
        private void Awake()
        {
            checkpoint = GetComponent<Checkpoint>();
        }

        /// <summary>Starts listening for checkpoints.</summary>
        private void OnEnable()
        {
            Checkpoint.Reached += OnReached;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            Checkpoint.Reached -= OnReached;
        }

        /// <summary>Shows the hint when this checkpoint is the one reached.</summary>
        /// <param name="reached">The checkpoint just reached.</param>
        private void OnReached(Checkpoint reached)
        {
            if (reached != checkpoint)
            {
                return;
            }

            StopAllCoroutines();
            StartCoroutine(Show());
        }

        /// <summary>Displays the message, waits, then fades it out. Stops if another hint took the text.</summary>
        private IEnumerator Show()
        {
            label.text = message;
            group.alpha = 1f;
            yield return new WaitForSeconds(showDuration);

            for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
            {
                if (label.text != message)
                {
                    yield break;
                }

                group.alpha = 1f - time / fadeDuration;
                yield return null;
            }

            if (label.text == message)
            {
                group.alpha = 0f;
            }
        }
    }
}