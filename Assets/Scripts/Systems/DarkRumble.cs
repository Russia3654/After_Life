using Unity.Cinemachine;
using UnityEngine;

namespace AfterLife.Systems
{
    /// <summary>Shakes the screen while the dark rises. The shake grows as the dark gets closer.</summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(CinemachineImpulseSource))]
    public class DarkRumble : MonoBehaviour
    {
        [Tooltip("The player.")]
        [SerializeField] private Transform player;
        [SerializeField, Min(0.1f)] private float secondsPerShake = 0.35f;
        [Tooltip("Distance at which the shake starts to grow.")]
        [SerializeField, Min(1f)] private float range = 12f;
        [SerializeField, Min(0f)] private float weakStrength = 0.1f;
        [SerializeField, Min(0f)] private float strongStrength = 0.4f;

        private SpriteRenderer darkSprite;
        private CinemachineImpulseSource source;
        private float timer;

        /// <summary>Caches the components.</summary>
        private void Awake()
        {
            darkSprite = GetComponent<SpriteRenderer>();
            source = GetComponent<CinemachineImpulseSource>();
        }

        /// <summary>Sends one shake at each interval while the dark is visible.</summary>
        private void Update()
        {
            if (!darkSprite.enabled)
            {
                return;
            }

            timer += Time.deltaTime;

            if (timer < secondsPerShake)
            {
                return;
            }

            timer = 0f;
            float gap = player.position.y - darkSprite.bounds.max.y;
            float closeness = Mathf.Clamp01(1f - gap / range);
            source.GenerateImpulseWithForce(Mathf.Lerp(weakStrength, strongStrength, closeness));
        }
    }
}