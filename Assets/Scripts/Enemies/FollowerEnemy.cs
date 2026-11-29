using UnityEngine;

namespace AfterLife.Enemies
{
    /// <summary>
    /// A huge floating creature that searches around its post, chases the target when it
    /// sees it, and gets stuck for good at a fixed point (the school entrance).
    /// </summary>
    public class FollowerEnemy : Enemy
    {
        private const float ArrivalDistance = 0.05f;

        [Header("Chase")]
        [Tooltip("Who to follow.")]
        [SerializeField]
        private Transform target;

        [Tooltip("The target is seen when it is right of and above this point.")]
        [SerializeField]
        private Vector2 sightPoint = new Vector2(22.5f, -3f);

        [Tooltip("The world x where the enemy gets stuck.")]
        [SerializeField]
        private float stopX = 33f;

        [Header("Search")]
        [Tooltip("Share of the move speed used while searching.")]
        [SerializeField, Range(0f, 1f)]
        private float searchSpeedMultiplier = 0.5f;

        private float homeX;
        private float searchDirection = 1f;

        /// <summary>Remembers the post it searches around.</summary>
        protected override void Awake()
        {
            base.Awake();
            homeX = transform.position.x;
        }

        /// <summary>Puts the enemy back at its post.</summary>
        public override void ResetToStart()
        {
            base.ResetToStart();
            searchDirection = 1f;
        }

        /// <summary>Stays stuck, chases a visible target, or searches.</summary>
        protected override void Move()
        {
            if (Body.position.x >= stopX - ArrivalDistance)
            {
                return;
            }

            if (CanSeeTarget())
            {
                MoveToX(Mathf.Min(target.position.x, stopX), Data.MoveSpeed);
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

        /// <summary>Moves horizontally toward a world x.</summary>
        /// <param name="goalX">Where to go.</param>
        /// <param name="speed">Units per second.</param>
        private void MoveToX(float goalX, float speed)
        {
            float x = Mathf.MoveTowards(Body.position.x, goalX, speed * Time.fixedDeltaTime);
            Body.MovePosition(new Vector2(x, Body.position.y));
        }
    }
}