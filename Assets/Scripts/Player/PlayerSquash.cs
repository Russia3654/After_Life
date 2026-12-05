using UnityEngine;

namespace AfterLife.Player
{
    /// <summary>Leans the flame into its movement and squashes or stretches it when jumping and landing.</summary>
    [RequireComponent(typeof(PlayerController), typeof(Rigidbody2D))]
    public class PlayerSquash : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("The child object that holds the player's sprite.")]
        [SerializeField]
        private Transform visual;

        [Tooltip("Half the height of the sprite. Keeps the feet in place while squashing.")]
        [SerializeField, Min(0f)]
        private float halfHeight = 0.5f;

        [Header("Lean")]
        [Tooltip("Degrees of lean at full speed.")]
        [SerializeField, Min(0f)]
        private float leanDegrees = 8f;

        [Tooltip("Horizontal speed that gives the full lean.")]
        [SerializeField, Min(0.1f)]
        private float fullLeanSpeed = 6.5f;

        [Tooltip("How quickly the lean follows the speed.")]
        [SerializeField, Min(0.1f)]
        private float leanSharpness = 12f;

        [Header("Squash and stretch")]
        [Tooltip("Scale right after a jump (narrow and tall).")]
        [SerializeField]
        private Vector2 jumpScale = new Vector2(0.8f, 1.25f);

        [Tooltip("Scale right after landing (wide and flat).")]
        [SerializeField]
        private Vector2 landScale = new Vector2(1.3f, 0.75f);

        [Tooltip("How quickly the scale returns to normal.")]
        [SerializeField, Min(0.1f)]
        private float recoverSharpness = 10f;

        private PlayerController controller;
        private Rigidbody2D body;
        private Vector3 baseLocalPosition;
        private Vector2 scale = Vector2.one;
        private float lean;
        private bool wasGrounded;

        /// <summary>Finds the parts and remembers where the visual sits.</summary>
        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            body = GetComponent<Rigidbody2D>();
            baseLocalPosition = visual.localPosition;
        }

        /// <summary>Starts listening for jumps.</summary>
        private void OnEnable()
        {
            PlayerController.Jumped += OnJumped;
        }

        /// <summary>Stops listening.</summary>
        private void OnDisable()
        {
            PlayerController.Jumped -= OnJumped;
        }

        /// <summary>Stretches the flame when the player jumps.</summary>
        private void OnJumped()
        {
            scale = jumpScale;
        }

        /// <summary>Squashes on landing, then eases the lean and the scale toward their targets.</summary>
        private void Update()
        {
            bool grounded = controller.IsGrounded;

            if (grounded && !wasGrounded)
            {
                scale = landScale;
            }

            wasGrounded = grounded;
            float easeLean = 1f - Mathf.Exp(-leanSharpness * Time.deltaTime);
            float easeScale = 1f - Mathf.Exp(-recoverSharpness * Time.deltaTime);
            float targetLean = -Mathf.Clamp(body.linearVelocity.x / fullLeanSpeed, -1f, 1f) * leanDegrees;
            lean = Mathf.Lerp(lean, targetLean, easeLean);
            scale = Vector2.Lerp(scale, Vector2.one, easeScale);

            visual.localRotation = Quaternion.Euler(0f, 0f, lean * Mathf.Sign(transform.localScale.x));
            visual.localScale = new Vector3(scale.x, scale.y, 1f);
            visual.localPosition = baseLocalPosition + Vector3.down * ((1f - scale.y) * halfHeight);
        }
    }
}