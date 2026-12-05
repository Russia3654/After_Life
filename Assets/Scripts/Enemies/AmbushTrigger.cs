using UnityEngine;
using AfterLife.Player;

namespace AfterLife.Enemies
{
    /// <summary>
    /// Keeps enemies asleep until the player enters this trigger, then wakes them at their start position.
    /// If the player respawns before the trigger, the enemies go back to sleep.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AmbushTrigger : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The enemies that sleep until the player arrives.")]
        [SerializeField]
        private Enemy[] sleepers;

        [Tooltip("The player, used to see where a respawn happens.")]
        [SerializeField]
        private Transform player;

        [Tooltip("Layers that wake the enemies (the Player layer).")]
        [SerializeField]
        private LayerMask playerLayers;

        private bool hasWoken;

        /// <summary>Makes sure the collider is a trigger.</summary>
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <summary>Starts with the enemies asleep.</summary>
        private void Awake()
        {
            SetSleeping(true);
        }

        /// <summary>Starts listening for respawns.</summary>
        private void OnEnable()
        {
            PlayerRespawn.Respawned += OnRespawned;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            PlayerRespawn.Respawned -= OnRespawned;
        }

        /// <summary>Wakes the enemies the first time the player enters.</summary>
        /// <param name="other">The collider that entered the trigger.</param>
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasWoken || (playerLayers.value & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            hasWoken = true;
            SetSleeping(false);

            foreach (Enemy sleeper in sleepers)
            {
                sleeper.ResetToStart();
            }
        }

        /// <summary>Puts the enemies back to sleep when the player respawns before this trigger.</summary>
        private void OnRespawned()
        {
            if (hasWoken && player.position.x < transform.position.x)
            {
                hasWoken = false;
                SetSleeping(true);
            }
        }

        /// <summary>Switches the sleepers on or off.</summary>
        /// <param name="isSleeping">True to put them to sleep.</param>
        private void SetSleeping(bool isSleeping)
        {
            foreach (Enemy sleeper in sleepers)
            {
                sleeper.gameObject.SetActive(!isSleeping);
            }
        }
    }
}