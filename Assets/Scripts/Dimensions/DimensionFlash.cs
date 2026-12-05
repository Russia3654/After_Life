using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using AfterLife.Dimensions;

namespace AfterLife.UI
{
    /// <summary>Flashes the screen with the colour of the new world when the player switches.</summary>
    [RequireComponent(typeof(Image))]
    public class DimensionFlash : MonoBehaviour
    {
        [Header("Colours")]
        [Tooltip("Flash colour when entering the Light world.")]
        [SerializeField]
        private Color lightColor = new Color(0.95f, 0.79f, 0.63f, 0.5f);

        [Tooltip("Flash colour when entering the Shadow world.")]
        [SerializeField]
        private Color shadowColor = new Color(0.61f, 0.59f, 0.79f, 0.5f);

        [Header("Timing")]
        [Tooltip("Seconds the flash takes to fade out.")]
        [SerializeField, Min(0.05f)]
        private float flashDuration = 0.3f;

        [Header("Camera punch (optional)")]
        [Tooltip("Gives the camera a tiny shake. Needs a Cinemachine Impulse Listener on the camera. Can be empty.")]
        [SerializeField]
        private CinemachineImpulseSource impulse;

        [Tooltip("Force of the camera punch.")]
        [SerializeField, Min(0f)]
        private float punchStrength = 0.1f;

        private Image image;
        private Dimension current;

        /// <summary>Finds the image and hides it.</summary>
        private void Awake()
        {
            image = GetComponent<Image>();
            image.raycastTarget = false;
            SetAlpha(0f);
        }

        /// <summary>Starts listening for world changes and player switches.</summary>
        private void OnEnable()
        {
            DimensionManager.DimensionChanged += OnDimensionChanged;
            DimensionManager.PlayerSwitched += OnPlayerSwitched;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            DimensionManager.DimensionChanged -= OnDimensionChanged;
            DimensionManager.PlayerSwitched -= OnPlayerSwitched;
        }

        /// <summary>Remembers the world without flashing (startup, respawn, load).</summary>
        /// <param name="dimension">The world that is now active.</param>
        private void OnDimensionChanged(Dimension dimension)
        {
            current = dimension;
        }

        /// <summary>Flashes the colour of the world the player just entered.</summary>
        private void OnPlayerSwitched()
        {
            StopAllCoroutines();
            StartCoroutine(Flash(current == Dimension.Light ? lightColor : shadowColor));

            if (impulse != null)
            {
                impulse.GenerateImpulseWithForce(punchStrength);
            }
        }

        /// <summary>Shows the colour, then fades it out. Uses real time so a pause does not freeze it.</summary>
        /// <param name="color">The flash colour.</param>
        private IEnumerator Flash(Color color)
        {
            image.color = color;

            for (float time = 0f; time < flashDuration; time += Time.unscaledDeltaTime)
            {
                SetAlpha(color.a * (1f - time / flashDuration));
                yield return null;
            }

            SetAlpha(0f);
        }

        /// <summary>Changes only the alpha of the image.</summary>
        /// <param name="alpha">The new alpha, 0 to 1.</param>
        private void SetAlpha(float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}