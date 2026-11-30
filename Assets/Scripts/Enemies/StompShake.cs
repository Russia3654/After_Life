using Unity.Cinemachine;
using UnityEngine;

namespace AfterLife.Enemies
{
    /// <summary>Shakes the camera with heavy steps while a giant enemy walks near the player.</summary>
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class StompShake : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Who feels the steps.")]
        [SerializeField]
        private Transform listener;

        [Header("Steps")]
        [Tooltip("Time between two steps.")]
        [SerializeField, Min(0.1f)]
        private float secondsPerStep = 0.45f;

        [Tooltip("Sideways distance at which the steps can no longer be felt.")]
        [SerializeField, Min(1f)]
        private float range = 20f;

        [Tooltip("Shake force when the enemy is right above or beside the player.")]
        [SerializeField, Min(0f)]
        private float strength = 0.25f;

        private CinemachineImpulseSource source;
        private float lastX;
        private float timer;

        /// <summary>Finds the shake source and remembers where the enemy is.</summary>
        private void Awake()
        {
            source = GetComponent<CinemachineImpulseSource>();
            lastX = transform.position.x;
        }

        /// <summary>Once per step, shakes if the enemy has walked and is close enough.</summary>
        private void Update()
        {
            timer += Time.deltaTime;

            if (timer < secondsPerStep)
            {
                return;
            }

            timer = 0f;
            float x = transform.position.x;
            bool hasWalked = !Mathf.Approximately(x, lastX);
            lastX = x;
            float closeness = 1f - Mathf.Abs(listener.position.x - x) / range;

            if (hasWalked && closeness > 0f)
            {
                source.GenerateImpulseWithForce(strength * closeness);
            }
        }
    }
}