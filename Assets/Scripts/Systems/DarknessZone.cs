using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace AfterLife.Systems
{
    /// <summary>
    /// Dims the world's light while the target is inside this area, and brings it back outside,
    /// so only the lights carried or placed there can be seen.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class DarknessZone : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The scene's global light.")]
        [SerializeField]
        private Light2D globalLight;

        [Tooltip("Whose position decides if it is dark.")]
        [SerializeField]
        private Transform target;

        [Header("Darkness")]
        [Tooltip("Global light strength inside the area.")]
        [SerializeField, Min(0f)]
        private float darkIntensity = 0.02f;

        [Tooltip("How much the light strength changes each second.")]
        [SerializeField, Min(0.01f)]
        private float fadeSpeed = 1.5f;

        private BoxCollider2D area;
        private float normalIntensity;

        /// <summary>Makes the area a trigger when the component is added.</summary>
        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        /// <summary>Remembers the area and the normal light strength.</summary>
        private void Awake()
        {
            area = GetComponent<BoxCollider2D>();
            normalIntensity = globalLight.intensity;
        }

        /// <summary>Fades the light toward the value for where the target is.</summary>
        private void Update()
        {
            float goal = area.OverlapPoint(target.position) ? darkIntensity : normalIntensity;
            globalLight.intensity = Mathf.MoveTowards(globalLight.intensity, goal, fadeSpeed * Time.deltaTime);
        }
    }
}