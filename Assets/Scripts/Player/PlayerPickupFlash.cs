using System.Collections;
using UnityEngine;
using AfterLife.Interactables;

namespace AfterLife.Player
{
    /// <summary>Tints the player's sprites for a moment when something is collected.</summary>
    public class PlayerPickupFlash : MonoBehaviour
    {
        [Header("Flash")]
        [Tooltip("The colour the sprites take at the start of the flash.")]
        [SerializeField]
        private Color flashColor = new Color(0.96f, 0.84f, 0.43f, 1f);

        [Tooltip("Seconds the colour takes to fade back to normal.")]
        [SerializeField, Min(0.05f)]
        private float flashDuration = 0.35f;

        private SpriteRenderer[] sprites;
        private Color[] originalColors;

        /// <summary>Remembers the normal colour of each sprite.</summary>
        private void Awake()
        {
            sprites = GetComponentsInChildren<SpriteRenderer>();
            originalColors = new Color[sprites.Length];

            for (int i = 0; i < sprites.Length; i++)
            {
                originalColors[i] = sprites[i].color;
            }
        }

        /// <summary>Starts listening for pickups.</summary>
        private void OnEnable()
        {
            Collectible.Collected += OnCollected;
        }

        /// <summary>Stops listening and restores the normal colours.</summary>
        private void OnDisable()
        {
            Collectible.Collected -= OnCollected;
            StopAllCoroutines();
            SetBlend(1f);
        }

        /// <summary>Starts a new flash for any pickup.</summary>
        /// <param name="item">What was collected.</param>
        private void OnCollected(Collectible item)
        {
            StopAllCoroutines();
            StartCoroutine(Flash());
        }

        /// <summary>Fades the sprites from the flash colour back to normal.</summary>
        private IEnumerator Flash()
        {
            for (float time = 0f; time < flashDuration; time += Time.deltaTime)
            {
                SetBlend(time / flashDuration);
                yield return null;
            }

            SetBlend(1f);
        }

        /// <summary>Sets every sprite between the flash colour (0) and its normal colour (1).</summary>
        /// <param name="blend">0 is the full flash, 1 is normal.</param>
        private void SetBlend(float blend)
        {
            for (int i = 0; i < sprites.Length; i++)
            {
                sprites[i].color = Color.Lerp(flashColor, originalColors[i], blend);
            }
        }
    }
}