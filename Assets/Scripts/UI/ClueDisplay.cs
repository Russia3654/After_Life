using System.Collections;
using TMPro;
using UnityEngine;
using AfterLife.Interactables;

namespace AfterLife.UI
{
    /// <summary>Shows the memory line of whatever was just collected, then fades it out.</summary>
    public class ClueDisplay : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Text that shows the line.")]
        [SerializeField]
        private TMP_Text label;

        [Tooltip("Fades the fog and the text together.")]
        [SerializeField]
        private CanvasGroup group;

        [Header("Timing")]
        [Tooltip("Seconds the line stays fully visible.")]
        [SerializeField, Min(0f)]
        private float showDuration = 4f;

        [Tooltip("Seconds the line takes to fade out.")]
        [SerializeField, Min(0.01f)]
        private float fadeDuration = 1f;

        /// <summary>Starts listening for pickups.</summary>
        private void OnEnable()
        {
            Collectible.Collected += OnCollected;
        }

        /// <summary>Starts hidden.</summary>
        private void Start()
        {
            group.alpha = 0f;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            Collectible.Collected -= OnCollected;
        }

        /// <summary>Shows the item's line if it has one.</summary>
        /// <param name="item">What was collected.</param>
        private void OnCollected(Collectible item)
        {
            if (string.IsNullOrWhiteSpace(item.Clue))
            {
                return;
            }

            StopAllCoroutines();
            StartCoroutine(Show(item.Clue));
        }

        /// <summary>Displays a line, waits, then fades it out.</summary>
        /// <param name="line">The text to show.</param>
        private IEnumerator Show(string line)
        {
            label.text = line;
            group.alpha = 1f;
            yield return new WaitForSeconds(showDuration);

            for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
            {
                group.alpha = 1f - time / fadeDuration;
                yield return null;
            }

            group.alpha = 0f;
        }
    }
}