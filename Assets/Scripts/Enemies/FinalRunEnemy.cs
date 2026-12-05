using UnityEngine;

namespace AfterLife.Enemies
{
    /// <summary>
    /// The Eater of the final run: it waits out of sight until the target passes a line,
    /// appears behind it, runs to the building that stops it, then patrols in front of it.
    /// </summary>
    public class FinalRunEnemy : Enemy
    {
        private const float Right = 1f;
        private const float Left = -1f;
        private const float ParabolaFactor = 4f;

        [Header("Chase")]
        [Tooltip("Who to chase.")]
        [SerializeField]
        private Transform target;

        [Tooltip("The chase starts when the target passes this x.")]
        [SerializeField]
        private float startX = 78f;

        [Tooltip("Where the enemy appears.")]
        [SerializeField]
        private Vector2 spawnPoint = new Vector2(70f, 0.9f);

        [Tooltip("Where the leap starts. Keep it out of the camera view, behind the school.")]
        [SerializeField]
        private Vector2 leapStart = new Vector2(56f, 14f);

        [Tooltip("Seconds the leap over the school takes.")]
        [SerializeField, Min(0.1f)]
        private float leapDuration = 1.4f;

        [Tooltip("How many units higher than the straight line the leap peaks.")]
        [SerializeField, Min(0f)]
        private float leapHeight = 4f;

        [Tooltip("Marker on the front wall of the building that stops the enemy.")]
        [SerializeField]
        private Transform stopPoint;

        [Tooltip("The picture behind the school windows, hidden during the chase.")]
        [SerializeField]
        private GameObject windowEater;

        [Header("Patrol")]
        [Tooltip("How far back from the wall it walks. Must be larger than the enemy's width.")]
        [SerializeField, Min(0f)]
        private float patrolDistance = 15f;

        [Tooltip("Units per second while patrolling.")]
        [SerializeField, Min(0f)]
        private float patrolSpeed = 3f;

        private Collider2D bodyCollider;
        private bool isChasing;
        private bool isPatrolling;
        private bool isLeaping;
        private float leapTime;
        private float direction = Right;

        /// <summary>Caches the collider.</summary>
        protected override void Awake()
        {
            base.Awake();
            bodyCollider = GetComponent<Collider2D>();
        }

        /// <summary>Ends the chase and puts the enemy back out of sight, facing right.</summary>
        public override void ResetToStart()
        {
            base.ResetToStart();
            isChasing = false;
            isPatrolling = false;
            isLeaping = false;
            direction = Right;
            windowEater.SetActive(true);
        }

        /// <summary>Waits for the target, then chases, then patrols.</summary>
        protected override void Move()
        {
            if (!isChasing)
            {
                if (target.position.x > startX)
                {
                    StartChase();
                }

                return;
            }
            if (isLeaping)
            {
                Leap();
                return;
            }

            TurnAtPatrolEnds();

            float speed = isPatrolling ? patrolSpeed : Data.MoveSpeed;
            float step = direction * speed * Time.fixedDeltaTime;
            Body.MovePosition(Body.position + Vector2.right * step);
        }

        /// <summary>Starts the leap from behind the school.</summary>
        private void StartChase()
        {
            isChasing = true;
            isLeaping = true;
            leapTime = 0f;
            Body.position = leapStart;
            transform.position = leapStart;
            windowEater.SetActive(false);
        }

        /// <summary>Flies in an arc over the school to the spawn point, then the chase begins.</summary>
        private void Leap()
        {
            leapTime += Time.fixedDeltaTime;
            float progress = Mathf.Clamp01(leapTime / leapDuration);
            Vector2 straight = Vector2.Lerp(leapStart, spawnPoint, progress);
            float arc = leapHeight * ParabolaFactor * progress * (1f - progress);
            Body.MovePosition(straight + Vector2.up * arc);
            isLeaping = progress < 1f;
        }

        /// <summary>Turns back at the building wall, and again at the far end of the patrol.</summary>
        private void TurnAtPatrolEnds()
        {
            Bounds bounds = bodyCollider.bounds;
            float wallX = stopPoint.position.x;

            if (direction > 0f && bounds.max.x >= wallX)
            {
                isPatrolling = true;
                Face(Left);
            }
            else if (direction < 0f && bounds.min.x <= wallX - patrolDistance)
            {
                Face(Right);
            }
        }

        /// <summary>Walks in the new direction and mirrors the sprite to match.</summary>
        /// <param name="newDirection">1 for right, -1 for left.</param>
        private void Face(float newDirection)
        {
            direction = newDirection;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * newDirection;
            transform.localScale = scale;
        }
    }
}