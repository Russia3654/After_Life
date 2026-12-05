using UnityEngine;
using AfterLife.Player;

namespace AfterLife.UI
{
    /// <summary>
    /// Shows a small "E" above the player while an interactable is in range.
    /// </summary>
    public class InteractPrompt : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The child object that holds the text and its background.")]
        [SerializeField]
        private GameObject visual;
        [Tooltip("Where the prompt sits, relative to the player.")]
        [SerializeField]
        private Vector2 offset = new Vector2(0f, 1.2f);

        private Transform player;

        /// <summary>Starts hidden and listens for range changes.</summary>
        private void OnEnable()
        {
            visual.SetActive(false);
            PlayerInteractor.TargetChanged += OnTargetChanged;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            PlayerInteractor.TargetChanged -= OnTargetChanged;
        }

        /// <summary>Remembers the player in range, or forgets it when out of range.</summary>
        /// <param name="target">The player transform, or null when nothing is in range.</param>
        private void OnTargetChanged(Transform target)
        {
            player = target;
        }

        /// <summary>Follows the player and shows or hides the visual.</summary>
        private void LateUpdate()
        {
            bool visible = player != null;
            visual.SetActive(visible);

            if (visible)
            {
                transform.position = (Vector2)player.position + offset;
            }
        }
    }
}