using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AfterLife.Systems;

namespace AfterLife.Player
{
    /// <summary>Blinks the player's sprites for a moment after a hit.</summary>
    [RequireComponent(typeof(Health))]
    public class PlayerFlicker : MonoBehaviour
    {
        [Header("Timing")]
        [Tooltip("Seconds the flicker lasts.")]
        [SerializeField, Min(0.1f)]
        private float flickerDuration = 1f;

        [Tooltip("Seconds between hiding and showing the sprites.")]
        [SerializeField, Min(0.02f)]
        private float blinkInterval = 0.08f;

        private readonly List<SpriteRenderer> blinking = new List<SpriteRenderer>();
        private Health health;

        /// <summary>Finds the health on this object.</summary>
        private void Awake()
        {
            health = GetComponent<Health>();
        }

        /// <summary>Starts listening for damage.</summary>
        private void OnEnable()
        {
            Health.Damaged += OnDamaged;
        }

        /// <summary>Stops listening and makes sure the sprites are visible again.</summary>
        private void OnDisable()
        {
            Health.Damaged -= OnDamaged;
            StopAllCoroutines();
            SetVisible(true);
        }

        /// <summary>Starts a new flicker when this object's health was hit.</summary>
        /// <param name="damaged">The health that took damage.</param>
        private void OnDamaged(Health damaged)
        {
            if (damaged != health)
            {
                return;
            }

            StopAllCoroutines();
            SetVisible(true);
            blinking.Clear();

            foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
            {
                if (sprite.enabled)
                {
                    blinking.Add(sprite);
                }
            }

            StartCoroutine(Flicker());
        }

        /// <summary>Hides and shows the sprites until the time is over.</summary>
        private IEnumerator Flicker()
        {
            bool visible = true;

            for (float time = 0f; time < flickerDuration; time += blinkInterval)
            {
                visible = !visible;
                SetVisible(visible);
                yield return new WaitForSeconds(blinkInterval);
            }

            SetVisible(true);
        }

        /// <summary>Shows or hides the sprites that were visible when the flicker began.</summary>
        /// <param name="visible">True to show them.</param>
        private void SetVisible(bool visible)
        {
            foreach (SpriteRenderer sprite in blinking)
            {
                sprite.enabled = visible;
            }
        }
    }
}