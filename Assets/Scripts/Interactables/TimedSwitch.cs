using System.Collections;
using TMPro;
using UnityEngine;
using AfterLife.Data;
using AfterLife.Dimensions;
using AfterLife.Player;

namespace AfterLife.Interactables
{
    /// <summary>
    /// A lever that raises one channel when pressed, counts down, then raises another channel.
    /// Pressing it again during the countdown starts the time over.
    /// </summary>
    public class TimedSwitch : Interactable
    {
        [Header("Setup")]
        [Tooltip("The channel raised when the lever is pressed (opens the door).")]
        [SerializeField]
        private GameEventChannel onChannel;
        [Tooltip("The channel raised when the time runs out (closes the door).")]
        [SerializeField]
        private GameEventChannel offChannel;
        [Tooltip("Plays the lever animation.")]
        [SerializeField]
        private DimensionAnimation visual;
        [Tooltip("World-space text that shows the seconds left. Can be empty.")]
        [SerializeField]
        private TMP_Text label;

        [Header("Timing")]
        [Tooltip("Seconds the door stays open.")]
        [SerializeField, Min(1f)]
        private float duration = 8f;

        private float remaining;
        private Coroutine countdown;

        /// <summary>Starts with the label hidden.</summary>
        private void Awake()
        {
            ShowLabel(false);
        }

        /// <summary>Starts listening for respawns.</summary>
        private void OnEnable()
        {
            PlayerRespawn.Respawned += Cancel;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            PlayerRespawn.Respawned -= Cancel;
        }

        /// <summary>Starts the countdown, or restarts it when it is already running.</summary>
        public override void Interact()
        {
            remaining = duration;

            if (countdown == null)
            {
                visual.Show(true);
                onChannel.Raise();
                countdown = StartCoroutine(Count());
            }

            ReportUse();
        }

        /// <summary>Counts the time down and updates the label, then finishes.</summary>
        private IEnumerator Count()
        {
            ShowLabel(true);

            while (remaining > 0f)
            {
                remaining -= Time.deltaTime;
                UpdateLabel();
                yield return null;
            }

            Finish();
        }

        /// <summary>Stops the countdown early and closes the door (used when the player respawns).</summary>
        private void Cancel()
        {
            if (countdown == null)
            {
                return;
            }

            StopCoroutine(countdown);
            Finish();
        }

        /// <summary>Resets the lever and raises the closing channel.</summary>
        private void Finish()
        {
            countdown = null;
            remaining = 0f;
            visual.Show(false);
            ShowLabel(false);
            offChannel.Raise();
        }

        /// <summary>Shows the whole seconds left.</summary>
        private void UpdateLabel()
        {
            if (label != null)
            {
                label.text = Mathf.CeilToInt(Mathf.Max(remaining, 0f)).ToString();
            }
        }

        /// <summary>Shows or hides the countdown text.</summary>
        /// <param name="isVisible">True to show it.</param>
        private void ShowLabel(bool isVisible)
        {
            if (label != null)
            {
                label.enabled = isVisible;
            }
        }
    }
}