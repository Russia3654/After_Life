using System.Collections;
using UnityEngine;
using AfterLife.UI;

namespace AfterLife.Player
{
    /// <summary>Keeps the player locked until the level is revealed, then lets them walk out of the entry door.</summary>
    [RequireComponent(typeof(PlayerController), typeof(PlayerInteractor), typeof(Rigidbody2D))]
    public class PlayerDoorEntrance : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The door the player comes out of. Empty means no walk, only a fade in.")]
        [SerializeField]
        private Transform entryDoor;

        [Header("Timing")]
        [Tooltip("Seconds the player takes to walk out and fade in.")]
        [SerializeField, Min(0.1f)]
        private float walkDuration = 0.6f;

        [Tooltip("The walk is skipped if the player starts further than this from the door.")]
        [SerializeField, Min(0f)]
        private float maxWalkDistance = 4f;

        private PlayerController controller;
        private PlayerInteractor interactor;
        private Rigidbody2D body;

        /// <summary>Locks the player and waits for the reveal.</summary>
        private void OnEnable()
        {
            controller = GetComponent<PlayerController>();
            interactor = GetComponent<PlayerInteractor>();
            body = GetComponent<Rigidbody2D>();
            controller.enabled = false;
            interactor.enabled = false;
            ScreenFader.Revealing += OnRevealing;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            ScreenFader.Revealing -= OnRevealing;
        }

        /// <summary>Starts the walk when the screen begins to lift.</summary>
        private void OnRevealing()
        {
            StartCoroutine(WalkOut());
        }

        /// <summary>Moves the player from the door to the start spot while the sprites fade in, then gives control back.</summary>
        private IEnumerator WalkOut()
        {
            SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>();
            Vector3 end = transform.position;
            bool walks = entryDoor != null && Mathf.Abs(end.x - entryDoor.position.x) <= maxWalkDistance;
            float startX = walks ? entryDoor.position.x : end.x;
            body.simulated = false;

            for (float time = 0f; time < walkDuration; time += Time.deltaTime)
            {
                float blend = time / walkDuration;
                transform.position = new Vector3(Mathf.Lerp(startX, end.x, blend), end.y, end.z);
                SetAlpha(sprites, blend);
                yield return null;
            }

            transform.position = end;
            SetAlpha(sprites, 1f);
            body.simulated = true;
            controller.enabled = true;
            interactor.enabled = true;
        }

        /// <summary>Sets the alpha of every player sprite.</summary>
        /// <param name="sprites">The sprites to change.</param>
        /// <param name="alpha">The new alpha, 0 to 1.</param>
        private static void SetAlpha(SpriteRenderer[] sprites, float alpha)
        {
            foreach (SpriteRenderer sprite in sprites)
            {
                Color color = sprite.color;
                color.a = alpha;
                sprite.color = color;
            }
        }
    }
}