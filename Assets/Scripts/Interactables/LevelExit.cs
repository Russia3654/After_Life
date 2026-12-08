using System;
using UnityEngine;

namespace AfterLife.Interactables
{
    /// <summary>
    /// The way out of a level. The player must press the interact key next to it.
    /// The game manager listens to <see cref="PlayerReachedExit"/>.
    /// </summary>
    public class LevelExit : Interactable
    {
        [Header("Story")]
        [Tooltip("Ticked on the arrivals door: leaving here misses the flight.")]
        [SerializeField]
        private bool missesFlight;

        /// <summary>True when the last exit used misses the flight.</summary>
        public static bool MissedFlight { get; private set; }

        /// <summary>Raised when the player uses the exit.</summary>
        public static event Action PlayerReachedExit;

        /// <summary>Raised just before <see cref="PlayerReachedExit"/>, with the door the player enters.</summary>
        public static event Action<Transform> Entered;

        /// <summary>Announces the exit when the player presses the interact key in range.</summary>
        public override void Interact()
        {
            MissedFlight = missesFlight;
            Entered?.Invoke(transform);
            PlayerReachedExit?.Invoke();
        }
    }
}