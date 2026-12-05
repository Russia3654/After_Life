using System.Collections;
using TMPro;
using UnityEngine;

namespace AfterLife.UI
{
    /// <summary>Keeps the starting text visible for a while when the level starts, then fades it out.</summary>
    public class TimedText : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The hint text.")]
        [SerializeField]
        private TMP_Text label;

        [Tooltip("Fades the fog and the text together.")]
        [SerializeField]
        private CanvasGroup group;

        [Header("Timing")]
        [Tooltip("Seconds the text stays fully visible.")]
        [SerializeField, Min(0f)]
        private float showDuration = 10f;

        [Tooltip("Seconds the text takes to fade out.")]
        [SerializeField, Min(0.01f)]
        private float fadeDuration = 1.5f;

        /// <summary>Starts the countdown. Does nothing if a checkpoint hint replaced the text.</summary>
        private IEnumerator Start()
        {
            string startText = label.text;
            yield return new WaitForSeconds(showDuration);

            for (float time = 0f; time < fadeDuration; time += Time.deltaTime)
            {
                if (label.text != startText)
                {
                    yield break;
                }

                group.alpha = 1f - time / fadeDuration;
                yield return null;
            }

            if (label.text == startText)
            {
                group.alpha = 0f;
            }
        }
    }
}