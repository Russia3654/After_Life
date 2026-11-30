using TMPro;
using UnityEngine;
using AfterLife.Systems;

namespace AfterLife.UI
{
    /// <summary>Shows the retries left while a final run is on.</summary>
    public class RunTriesDisplay : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The level's retry counter.")]
        [SerializeField]
        private RunTries runTries;

        [Tooltip("The text to fill.")]
        [SerializeField]
        private TMP_Text label;

        [Tooltip("{0} is replaced by the number left.")]
        [SerializeField]
        private string format = "Tries left: {0}";

        /// <summary>Starts listening and draws the current state.</summary>
        private void OnEnable()
        {
            runTries.Changed += Show;
            Show();
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            runTries.Changed -= Show;
        }

        /// <summary>Writes the count, or nothing before the run.</summary>
        private void Show()
        {
            label.text = runTries.IsRunning ? string.Format(format, runTries.Left) : string.Empty;
        }
    }
}