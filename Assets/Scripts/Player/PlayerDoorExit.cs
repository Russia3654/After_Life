using System.Collections;
using UnityEngine;
using AfterLife.Interactables;

namespace AfterLife.Player
{
    /// <summary>Takes control away and walks the player into the exit door, fading the sprites out.</summary>
    [RequireComponent(typeof(PlayerController), typeof(PlayerInteractor), typeof(Rigidbody2D))]
    public class PlayerDoorExit : MonoBehaviour
    {
        [Header("Timing")]
        [Tooltip("Seconds the player takes to walk into the door and fade out.")]
        [SerializeField, Min(0.1f)]
        private float walkDuration = 0.6f;

        private PlayerController controller;
        private PlayerInteractor interactor;
        private Rigidbody2D body;

        /// <summary>Finds the parts that are switched off during the exit.</summary>
        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            interactor = GetComponent<PlayerInteractor>();
            body = GetComponent<Rigidbody2D>();
        }

        /// <summary>Starts listening for the exit door.</summary>
        private void OnEnable()
        {
            LevelExit.Entered += OnEntered;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            LevelExit.Entered -= OnEntered;
        }

        /// <summary>Locks the player and starts the walk into the door.</summary>
        /// <param name="door">The exit door the player uses.</param>
        private void OnEntered(Transform door)
        {
            controller.enabled = false;
            interactor.enabled = false;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
            StartCoroutine(WalkInto(door.position.x));
        }

        /// <summary>Moves the player to the door's centre while the sprites fade out.</summary>
        /// <param name="doorX">The horizontal position of the door.</param>
        private IEnumerator WalkInto(float doorX)
        {
            SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>();
            float startX = transform.position.x;

            for (float time = 0f; time < walkDuration; time += Time.deltaTime)
            {
                float blend = time / walkDuration;
                Vector3 position = transform.position;
                position.x = Mathf.Lerp(startX, doorX, blend);
                transform.position = position;

                foreach (SpriteRenderer sprite in sprites)
                {
                    Color color = sprite.color;
                    color.a = 1f - blend;
                    sprite.color = color;
                }

                yield return null;
            }
        }
    }
}