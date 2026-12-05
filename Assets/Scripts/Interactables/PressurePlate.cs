using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AfterLife.Data;

namespace AfterLife.Interactables
{
    /// <summary>
    /// A floor plate that raises one channel when something steps on it and another when everything has left
    /// (after a release delay). Things that are switched off while on the plate stop counting.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class PressurePlate : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Unique, never-changing ID used by the save system.")]
        [SerializeField]
        private string uniqueId;
        [Tooltip("Layers that can press the plate (Player and Pushable).")]
        [SerializeField]
        private LayerMask presserLayers;

        [Header("Channels")]
        [Tooltip("Raised when the plate becomes pressed.")]
        [SerializeField]
        private GameEventChannel pressedChannel;
        [Tooltip("Raised when the plate is released.")]
        [SerializeField]
        private GameEventChannel releasedChannel;

        [Header("Visuals")]
        [Tooltip("Sprite renderer tinted while the plate is pressed.")]
        [SerializeField]
        private SpriteRenderer spriteRenderer;
        [Tooltip("Color shown while the plate is pressed.")]
        [SerializeField]
        private Color pressedColor = new Color(0.961f, 0.843f, 0.431f);
        [Tooltip("Seconds the plate stays active after the last object leaves. The color fades back during this time.")]
        [SerializeField, Min(0f)]
        private float releaseDelay = 0.5f;

        private readonly HashSet<Collider2D> pressers = new HashSet<Collider2D>();
        private Color releasedColor;
        private bool isActive;
        private Coroutine releaseRoutine;

        /// <summary>The stable ID of this plate.</summary>
        public string UniqueId => uniqueId;

        /// <summary>True while the plate is on, including its release delay.</summary>
        public bool IsPressed => isActive;

        /// <summary>Raised when any plate becomes pressed.</summary>
        public static event System.Action Pressed;

        /// <summary>Makes sure the collider is a trigger.</summary>
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <summary>Remembers the idle color of the plate.</summary>
        private void Awake()
        {
            releasedColor = spriteRenderer.color;
        }

        /// <summary>Adds a presser that entered the plate.</summary>
        /// <param name="other">The collider that entered.</param>
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsPresser(other))
            {
                pressers.Add(other);
            }
        }

        /// <summary>Removes a presser that left the plate.</summary>
        /// <param name="other">The collider that left.</param>
        private void OnTriggerExit2D(Collider2D other)
        {
            pressers.Remove(other);
        }

        /// <summary>Drops pressers that were destroyed or switched off, then turns the plate on or starts its release.</summary>
        private void FixedUpdate()
        {
            pressers.RemoveWhere(presser => presser == null || !presser.enabled);

            if (pressers.Count > 0)
            {
                CancelPendingRelease();

                if (!isActive)
                {
                    Activate();
                }
            }
            else if (isActive && releaseRoutine == null)
            {
                releaseRoutine = StartCoroutine(ReleaseAfterDelay());
            }
        }

        /// <summary>Fades the color back over the release delay, then deactivates the plate.</summary>
        private IEnumerator ReleaseAfterDelay()
        {
            for (float time = 0f; time < releaseDelay; time += Time.deltaTime)
            {
                spriteRenderer.color = Color.Lerp(pressedColor, releasedColor, time / releaseDelay);
                yield return null;
            }

            releaseRoutine = null;
            Deactivate();
        }

        /// <summary>Stops a release that is waiting and shows the full pressed color again.</summary>
        private void CancelPendingRelease()
        {
            if (releaseRoutine == null)
            {
                return;
            }

            StopCoroutine(releaseRoutine);
            releaseRoutine = null;
            spriteRenderer.color = pressedColor;
        }

        /// <summary>Turns the plate on: tints it and raises the pressed channel.</summary>
        private void Activate()
        {
            isActive = true;
            spriteRenderer.color = pressedColor;
            pressedChannel.Raise();
            Pressed?.Invoke();
        }

        /// <summary>Turns the plate off: restores its color and raises the released channel.</summary>
        private void Deactivate()
        {
            isActive = false;
            spriteRenderer.color = releasedColor;
            releasedChannel.Raise();
        }

        /// <summary>True when the collider belongs to a layer that can press the plate.</summary>
        /// <param name="other">The collider to test.</param>
        private bool IsPresser(Collider2D other)
        {
            return (presserLayers.value & (1 << other.gameObject.layer)) != 0;
        }
    }
}