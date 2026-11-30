using UnityEngine;

namespace AfterLife.Data
{
    /// <summary>Tunable stats shared by every enemy of one kind.</summary>
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "AfterLife/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Combat")]
        [Tooltip("Hit points the player loses on touch.")]
        [SerializeField, Min(1)]
        private int contactDamage = 1;

                [Tooltip("Dying to this enemy uses up a try in a final run. Tick it for the Eater only.")]
        [SerializeField]
        private bool costsRunTry;

        /// <summary>True if dying to this enemy uses up a try in a final run.</summary>
        public bool CostsRunTry => costsRunTry;

        [Header("Movement")]
        [Tooltip("Units per second.")]
        [SerializeField, Min(0f)]
        private float moveSpeed = 2f;
        [Tooltip("Distance travelled to each side of the start position.")]
        [SerializeField, Min(0f)]
        private float patrolDistance = 3f;

        [Header("Chasing")]
        [Tooltip("Distance at which a chaser notices the player.")]
        [SerializeField, Min(0f)]
        private float detectionRange = 6f;
        [Tooltip("Upward speed of a chaser's jump.")]
        [SerializeField, Min(0f)]
        private float jumpVelocity = 10f;

        /// <summary>Hit points the player loses on touch.</summary>
        public int ContactDamage => contactDamage;

        /// <summary>Units per second.</summary>
        public float MoveSpeed => moveSpeed;

        /// <summary>Distance travelled to each side of the start position.</summary>
        public float PatrolDistance => patrolDistance;

        /// <summary>Distance at which a chaser notices the player.</summary>
        public float DetectionRange => detectionRange;

        /// <summary>Upward speed of a chaser's jump.</summary>
        public float JumpVelocity => jumpVelocity;
    }
}