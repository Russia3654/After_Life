using System;
using UnityEngine;

namespace AfterLife.Interactables
{
    /// <summary>A place that brings back a memory the first time the player enters it.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class MemorySpot : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Layers that can trigger the memory (the Player layer).")]
        [SerializeField]
        private LayerMask playerLayers;

        [Header("Story")]
        [Tooltip("Lines shown in order.")]
        [SerializeField, TextArea]
        private string[] lines;

        // ponytail: remembered for this visit only; save an ID if replaying after Continue matters.
        private bool hasPlayed;

        /// <summary>Raised with the lines to show.</summary>
        public static event Action<string[]> Entered;

        /// <summary>Makes sure the collider is a trigger.</summary>
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <summary>Announces the memory once.</summary>
        /// <param name="other">The collider that entered.</param>
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasPlayed || (playerLayers.value & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            hasPlayed = true;
            Entered?.Invoke(lines);
        }
    }
}