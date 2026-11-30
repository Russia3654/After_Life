using UnityEngine;

namespace AfterLife.Enemies
{
    /// <summary>
    /// The Eater of the final run: it waits out of sight until the target passes a line,
    /// then appears behind it and runs until it reaches the building that stops it.
    /// </summary>
    public class FinalRunEnemy : Enemy
    {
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

        [Tooltip("Marker on the front wall of the building that stops the enemy.")]
        [SerializeField]
        private Transform stopPoint;

        [Tooltip("The picture behind the school windows, hidden during the chase.")]
        [SerializeField]
        private GameObject windowEater;

        private Collider2D bodyCollider;
        private bool isChasing;

        /// <summary>Caches the collider.</summary>
        protected override void Awake()
        {
            base.Awake();
            bodyCollider = GetComponent<Collider2D>();
        }

        /// <summary>Ends the chase and puts the enemy back out of sight.</summary>
        public override void ResetToStart()
        {
            base.ResetToStart();
            isChasing = false;
            windowEater.SetActive(true);
        }

        /// <summary>Waits for the target, then runs right until the building.</summary>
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

            if (bodyCollider.bounds.max.x >= stopPoint.position.x)
            {
                return;
            }

            float step = Data.MoveSpeed * Time.fixedDeltaTime;
            Body.MovePosition(Body.position + Vector2.right * step);
        }

        /// <summary>Appears at the spawn point and begins running.</summary>
        private void StartChase()
        {
            isChasing = true;
            Body.position = spawnPoint;
            transform.position = spawnPoint;
            windowEater.SetActive(false);
        }
    }
}