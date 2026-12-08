using System.Collections;
using UnityEngine;
using AfterLife.Data;
using AfterLife.Dimensions;
using AfterLife.Interactables;
using AfterLife.Player;

namespace AfterLife.Systems
{
    /// <summary>The final escape: taking the secret orb drops the player and the dark rises.</summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class EscapeRun : MonoBehaviour
    {
        [Header("Start")]
        [SerializeField] private string secretOrbId = "l5_orb_secret";
        [SerializeField] private Checkpoint startCheckpoint;
        [SerializeField] private PlayerRespawn playerRespawn;
        [Tooltip("Opens the door at the top of the tower.")]
        [SerializeField] private GameEventChannel exitChannel;

        [Header("Rising dark")]
        [SerializeField, Min(0.1f)] private float speed = 1.5f;
        [SerializeField, Min(0f)] private float startDelay = 3f;
        [SerializeField, Min(0f)] private float riseHeight = 53f;

        private SpriteRenderer darkSprite;
        private Collider2D darkZone;
        private Vector3 startPosition;
        private float delayLeft;
        private bool isRising;

        /// <summary>Hides the dark until the escape starts.</summary>
        private void Awake()
        {
            darkSprite = GetComponent<SpriteRenderer>();
            darkZone = GetComponent<Collider2D>();
            startPosition = transform.position;
            SetVisible(false);
        }

        /// <summary>Listens for the orb, the checkpoint and respawns.</summary>
        private void OnEnable()
        {
            Collectible.Collected += OnCollected;
            Checkpoint.Reached += OnCheckpointReached;
            PlayerRespawn.Respawned += RestartRise;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            Collectible.Collected -= OnCollected;
            Checkpoint.Reached -= OnCheckpointReached;
            PlayerRespawn.Respawned -= RestartRise;
        }

        /// <summary>Raises the dark after the delay.</summary>
        private void Update()
        {
            if (!isRising)
            {
                return;
            }

            if (delayLeft > 0f)
            {
                delayLeft -= Time.deltaTime;
                return;
            }

            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, startPosition.y + riseHeight, speed * Time.deltaTime);
            transform.position = position;
        }

        /// <summary>Starts the drop when the secret orb is taken.</summary>
        /// <param name="item">The collected item.</param>
        private void OnCollected(Collectible item)
        {
            if (item.UniqueId == secretOrbId)
            {
                StartCoroutine(Drop());
            }
        }

        /// <summary>Moves the player to the bottom of the tower.</summary>
        private IEnumerator Drop()
        {
            // Wait one frame so the orb is counted and hidden before the game saves.
            yield return null;
            startCheckpoint.Activate();
            playerRespawn.RestoreTo(startCheckpoint.RespawnPosition, Dimension.Light);
        }

        /// <summary>Begins the escape, also when a saved game is loaded.</summary>
        /// <param name="checkpoint">The checkpoint that was reached.</param>
        private void OnCheckpointReached(Checkpoint checkpoint)
        {
            if (checkpoint != startCheckpoint)
            {
                return;
            }

            SetVisible(true);
            exitChannel.Raise();
            RestartRise();
        }

        /// <summary>Puts the dark back at the bottom.</summary>
        private void RestartRise()
        {
            if (!startCheckpoint.IsReached)
            {
                return;
            }

            transform.position = startPosition;
            delayLeft = startDelay;
            isRising = true;
        }

        /// <summary>Shows or hides the dark and its damage area.</summary>
        /// <param name="isVisible">True during the escape.</param>
        private void SetVisible(bool isVisible)
        {
            darkSprite.enabled = isVisible;
            darkZone.enabled = isVisible;
        }
    }
}