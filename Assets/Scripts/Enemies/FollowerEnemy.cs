using UnityEngine;

namespace AfterLife.Enemies
{
    /// <summary>
    /// A huge creature that searches around its post, chases the target when it sees it,
    /// and is stopped by any wall in front of it, such as the one over a small door.
    /// </summary>
    public class FollowerEnemy : Enemy
    {
        private const float ArrivalDistance = 0.05f;
        private const float ProbeLength = 0.2f;
        private const float ProbeShrink = 0.8f;

        [Header("Chase")]
        [Tooltip("Who to follow.")]
        [SerializeField]
        private Transform target;

        [Tooltip("The target is seen when it is right of and above this point.")]
        [SerializeField]
        private Vector2 sightPoint = new Vector2(22.5f, -3f);

        [Tooltip("Walls on these layers stop the enemy.")]
        [SerializeField]
        private LayerMask wallLayers;

        [Header("Search")]
        [Tooltip("Share of the move speed used while searching.")]
        [SerializeField, Range(0f, 1f)]
        private float searchSpeedMultiplier = 0.5f;

        private Collider2D bodyCollider;
        private float homeX;
        private float searchDirection = 1f;

        /// <summary>Caches the collider and remembers the post it searches around.</summary>
        protected override void Awake()
        {
            base.Awake();
            bodyCollider = GetComponent<Collider2D>();
            homeX = transform.position.x;
        }

        /// <summary>Puts the enemy back at its post.</summary>
        public override void ResetToStart()
        {
            base.ResetToStart();
            searchDirection = 1f;
        }

        /// <summary>Chases a visible target, otherwise searches.</summary>
        protected override void Move()
        {
            if (CanSeeTarget())
            {
                MoveToX(target.position.x, Data.MoveSpeed);
                return;
            }

            Search();
        }

        /// <summary>True when the target is above ground and past the sight point.</summary>
        private bool CanSeeTarget()
        {
            Vector2 position = target.position;
            return position.x > sightPoint.x && position.y > sightPoint.y;
        }

        /// <summary>Paces between the two ends of the patrol distance.</summary>
        private void Search()
        {
            float goalX = homeX + searchDirection * Data.PatrolDistance;
            if (Mathf.Abs(Body.position.x - goalX) < ArrivalDistance)
            {
                searchDirection = -searchDirection;
            }

            MoveToX(goalX, Data.MoveSpeed * searchSpeedMultiplier);
        }

        /// <summary>Moves horizontally toward a world x unless a wall is in the way.</summary>
        /// <param name="goalX">Where to go.</param>
        /// <param name="speed">Units per second.</param>
        private void MoveToX(float goalX, float speed)
        {
            if (IsWallToward(goalX))
            {
                return;
            }

            float x = Mathf.MoveTowards(Body.position.x, goalX, speed * Time.fixedDeltaTime);
            Body.MovePosition(new Vector2(x, Body.position.y));
        }

        /// <summary>True when a wall touches the side of the body that faces the goal.</summary>
        /// <param name="goalX">Where the enemy wants to go.</param>
        private bool IsWallToward(float goalX)
        {
            float direction = Mathf.Sign(goalX - Body.position.x);
            Bounds bounds = bodyCollider.bounds;
            float x = bounds.center.x + direction * (bounds.extents.x + ProbeLength * 0.5f);
            Vector2 center = new Vector2(x, bounds.center.y);
            Vector2 size = new Vector2(ProbeLength, bounds.size.y * ProbeShrink);

            return Physics2D.OverlapBox(center, size, 0f, wallLayers) != null;
        }
    }
}