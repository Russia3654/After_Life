using System;
using UnityEngine;
using AfterLife.Data;
using AfterLife.Interactables;

namespace AfterLife.Systems
{
    /// <summary>
    /// Counts the retries of a final run. It starts at a run checkpoint, each death uses one retry,
    /// and dying with none left starts the whole game again.
    /// </summary>
    public class RunTries : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Holds the number of retries.")]
        [SerializeField]
        private GameSettings settings;

        [Tooltip("The player's health.")]
        [SerializeField]
        private Health playerHealth;

        [Tooltip("Reaching any of these means the final run has started.")]
        [SerializeField]
        private Checkpoint[] runCheckpoints;

        /// <summary>Raised when the run starts or the count changes.</summary>
        public event Action Changed;

        /// <summary>Raised when a death costs the soul. True when no try is left.</summary>
        public event Action<bool> SoulEaten;

        /// <summary>True once the final run has started.</summary>
        public bool IsRunning { get; private set; }

        /// <summary>Retries already used.</summary>
        public int Used { get; private set; }

        /// <summary>Retries still available.</summary>
        public int Left => Mathf.Max(settings.RunRetries - Used, 0);

        /// <summary>Starts listening for checkpoints and deaths.</summary>
        private void OnEnable()
        {
            Checkpoint.Reached += OnCheckpointReached;
            playerHealth.Died += OnDied;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            Checkpoint.Reached -= OnCheckpointReached;
            playerHealth.Died -= OnDied;
        }

        /// <summary>Sets the used count from a save.</summary>
        /// <param name="used">Retries used before the game was closed.</param>
        public void Restore(int used)
        {
            Used = used;
            Changed?.Invoke();
        }

        /// <summary>Starts the run when one of its checkpoints is reached.</summary>
        /// <param name="checkpoint">The checkpoint just reached.</param>
        private void OnCheckpointReached(Checkpoint checkpoint)
        {
            if (Array.IndexOf(runCheckpoints, checkpoint) < 0)
            {
                return;
            }

            IsRunning = true;
            Changed?.Invoke();
        }

        /// <summary>Uses a try, or erases the save when none is left.</summary>
        private void OnDied()
        {
            if (!IsRunning || playerHealth.LastHitSparesTry)
            {
                return;
            }

            bool isFinal = Left == 0;

            if (isFinal)
            {
                SaveSystem.Delete();
            }
            else
            {
                Used++;
                Changed?.Invoke();
                SaveUsed();
            }

            SoulEaten?.Invoke(isFinal);
        }

        /// <summary>Writes the count at once, so quitting does not give the retry back.</summary>
        private void SaveUsed()
        {
            if (SaveSystem.TryLoad(out SaveData data))
            {
                data.UsedTries = Used;
                SaveSystem.Save(data);
            }
        }
    }
}