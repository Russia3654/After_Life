using UnityEngine;

namespace AfterLife.Enemies
{
    /// <summary>
    /// The Eater seen through the school windows: a picture with no collider that drifts
    /// after the target once it is deep inside the school.
    /// </summary>
    public class WindowStalker : MonoBehaviour
    {
        [Header("Follow")]
        [Tooltip("Who to follow.")]
        [SerializeField]
        private Transform target;

        [Tooltip("Units per second. Slower than the player, so it arrives late.")]
        [SerializeField, Min(0f)]
        private float speed = 2.5f;

        [Header("Area")]
        [Tooltip("It starts following once the target is right of this x.")]
        [SerializeField]
        private float appearX = 50f;

        [Tooltip("It never goes further right than this x.")]
        [SerializeField]
        private float lastX = 71f;

        private float hiddenX;

        /// <summary>Remembers the hiding place, where no window shows it.</summary>
        private void Awake()
        {
            hiddenX = transform.position.x;
        }

        /// <summary>Drifts after the target, or back to the hiding place.</summary>
        private void Update()
        {
            float targetX = target.position.x;
            float goalX = targetX > appearX ? Mathf.Min(targetX, lastX) : hiddenX;

            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, goalX, speed * Time.deltaTime);
            transform.position = position;
        }
    }
}