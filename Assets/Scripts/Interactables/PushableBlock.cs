using UnityEngine;
using UnityEngine.InputSystem;
using AfterLife.Player;

namespace AfterLife.Interactables
{
    /// <summary>
    /// A crate the player pushes by walking into it. It never rotates and can be reset to its start position.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PushableBlock : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Unique, never-changing ID used by the save system.")]
        [SerializeField]
        private string uniqueId;

        [Tooltip("R puts the block back when the player is this close.")]
        [SerializeField, Min(0f)]
        private float resetRange = 20f;

        private Transform player;

        private Rigidbody2D body;
        private Vector3 startPosition;

        /// <summary>The stable ID of this block.</summary>
        public string UniqueId => uniqueId;

        /// <summary>Sets sensible defaults when the component is added: heavy and unable to rotate.</summary>
        private void Reset()
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.mass = 3f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        /// <summary>Caches the Rigidbody2D and remembers where the block started.</summary>
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            startPosition = transform.position;
        }

        /// <summary>Puts a stuck block back when the player presses R nearby.</summary>
        private void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.rKey.wasPressedThisFrame)
            {
                return;
            }

            if (player == null)
            {
                player = FindAnyObjectByType<PlayerController>().transform;
            }

            if (Vector2.Distance(player.position, transform.position) <= resetRange)
            {
                ResetToStart();
            }
        }

        /// <summary>Puts the block back where it started.</summary>
        public void ResetToStart()
        {
            MoveTo(startPosition);
        }

        /// <summary>Moves the block and stops it.</summary>
        /// <param name="position">The new position.</param>
        public void MoveTo(Vector3 position)
        {
            body.linearVelocity = Vector2.zero;
            body.position = position;
            transform.position = position;
        }
    }
}