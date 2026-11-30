using System;
using UnityEngine;

namespace AfterLife.Systems
{
    /// <summary>
    /// Tracks hit points. Hazards and enemies call <see cref="TakeDamage"/>; respawn and the HUD listen to the events.
    /// </summary>
    public class Health : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Hit points when full.")]
        [SerializeField, Min(1)]
        private int maxHealth = 3;
        [Tooltip("Seconds after a hit during which further damage is ignored.")]
        [SerializeField, Min(0f)]
        private float invulnerabilityTime = 1f;

        private float invulnerableUntil;

        /// <summary>Raised when health changes, with the current and maximum values.</summary>
        public event Action<int, int> Changed;

        /// <summary>Raised once when health reaches zero.</summary>
        public event Action Died;
        /// <summary>Raised after any health takes damage, fatal or not.</summary>
        public static event Action<Health> Damaged;

        /// <summary>Current hit points.</summary>
        public int Current { get; private set; }

        /// <summary>True if the latest hit must not use up a try in a final run.</summary>
        public bool LastHitSparesTry { get; private set; }

        /// <summary>Soul-eaten lines of the latest hit. Empty means the default lines.</summary>
        public string[] LastDeathLines { get; private set; }

        /// <summary>True when no hit points remain.</summary>
        public bool IsDead => Current <= 0;

        /// <summary>True when no hit points are missing.</summary>
        public bool IsFull => Current >= maxHealth;

        /// <summary>Starts at full health.</summary>
        private void Awake()
        {
            Current = maxHealth;
        }

        /// <summary>Removes hit points unless the object is dead or still invulnerable.</summary>
        /// <param name="amount">Hit points to remove.</param>
        /// <param name="sparesTry">True if dying from this hit costs no try in a final run.</param>
        /// <param name="deathLines">Soul-eaten lines to show if this hit kills.</param>
        public void TakeDamage(int amount, bool sparesTry = false, string[] deathLines = null)
        {
            if (amount <= 0 || IsDead || Time.time < invulnerableUntil)
            {
                return;
            }

            invulnerableUntil = Time.time + invulnerabilityTime;
            LastHitSparesTry = sparesTry;
            LastDeathLines = deathLines;
            Current = Mathf.Max(Current - amount, 0);
            Changed?.Invoke(Current, maxHealth);
            Damaged?.Invoke(this);

            if (IsDead)
            {
                Died?.Invoke();
            }
        }

        /// <summary>Gives back hit points, up to the maximum. Does nothing when dead.</summary>
        /// <param name="amount">Hit points to restore.</param>
        public void Heal(int amount)
        {
            if (amount <= 0 || IsDead || IsFull)
            {
                return;
            }

            Current = Mathf.Min(Current + amount, maxHealth);
            Changed?.Invoke(Current, maxHealth);
        }

        /// <summary>Sets the hit points, kept between 1 and the maximum.</summary>
        /// <param name="value">The new hit points.</param>
        public void SetCurrent(int value)
        {
            Current = Mathf.Clamp(value, 1, maxHealth);
            Changed?.Invoke(Current, maxHealth);
        }

        /// <summary>Test helper: deals one damage from the component's context menu.</summary>
        [ContextMenu("Take 1 Damage")]
        private void TakeOneDamage()
        {
            TakeDamage(1);
        }
    }
}