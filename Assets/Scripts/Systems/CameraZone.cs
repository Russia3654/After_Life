using Unity.Cinemachine;
using UnityEngine;

namespace AfterLife.Systems
{
    /// <summary>
    /// While the player is inside this trigger, a second Cinemachine camera takes over from the main one.
    /// The camera brain blends between the two.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CameraZone : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The camera that is active while the player is in this zone. Give it a higher priority than the main camera.")]
        [SerializeField]
        private CinemachineCamera zoneCamera;

        [Tooltip("Layers that trigger the zone (the Player layer).")]
        [SerializeField]
        private LayerMask playerLayers;

        /// <summary>Makes sure the collider is a trigger.</summary>
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <summary>Starts with the zone camera off, so the main camera is in control.</summary>
        private void Awake()
        {
            zoneCamera.gameObject.SetActive(false);
        }

        /// <summary>Switches to the zone camera when the player enters.</summary>
        /// <param name="other">The collider that entered the trigger.</param>
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                zoneCamera.gameObject.SetActive(true);
            }
        }

        /// <summary>Goes back to the main camera when the player leaves.</summary>
        /// <param name="other">The collider that left the trigger.</param>
        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                zoneCamera.gameObject.SetActive(false);
            }
        }

        /// <summary>Checks whether a collider belongs to the player layers.</summary>
        /// <param name="other">The collider to test.</param>
        /// <returns>True if it is on a player layer.</returns>
        private bool IsPlayer(Collider2D other)
        {
            return (playerLayers.value & (1 << other.gameObject.layer)) != 0;
        }
    }
}