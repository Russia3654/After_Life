using System.Collections.Generic;
using UnityEngine;
using AfterLife.Player;

namespace AfterLife.Interactables
{
    /// <summary>
    /// A solid platform that travels back and forth between its start and a second point, carrying the player on top.
    /// Put it under the LightWorld or ShadowWorld group to make it exist in one world only.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class MovingPlatform : MonoBehaviour
    {
        private const float TopTolerance = 0.15f;

        [Header("Movement")]
        [Tooltip("How far the platform travels from its start position.")]
        [SerializeField]
        private Vector2 travel = new Vector2(6f, 0f);
        [Tooltip("Units per second.")]
        [SerializeField, Min(0.1f)]
        private float speed = 2.5f;
        [Tooltip("Seconds the player must stand on it before it leaves.")]
        [SerializeField, Min(0f)]
        private float rideDelay = 0.4f;
        [Tooltip("The empty platform comes when the player is this close to its other stop.")]
        [SerializeField, Min(0f)]
        private float callRadius = 4f;

        private readonly HashSet<PlayerController> riders = new HashSet<PlayerController>();
        private Rigidbody2D body;
        private Collider2D platformCollider;
        private Transform player;
        private Vector2 pointA;
        private Vector2 pointB;
        private Vector2 target;
        private float boardedTime;
        private bool isMoving;
        private bool hasRidden;

        /// <summary>Sets a kinematic, interpolated body when the component is added.</summary>
        private void Reset()
        {
            Rigidbody2D rigidbody = GetComponent<Rigidbody2D>();
            rigidbody.bodyType = RigidbodyType2D.Kinematic;
            rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        /// <summary>Remembers the two end points and finds the player.</summary>
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            platformCollider = GetComponent<Collider2D>();
            player = FindAnyObjectByType<PlayerController>().transform;
            pointA = body.position;
            pointB = pointA + travel;
            target = pointB;
        }

        /// <summary>Waits for the player, moves to the other end, and tells the riders the speed.</summary>
        private void FixedUpdate()
        {
            Vector2 delta = Vector2.zero;

            if (body.simulated && isMoving)
            {
                Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
                delta = next - body.position;
                body.MovePosition(next);

                if (next == target)
                {
                    target = target == pointB ? pointA : pointB;
                    isMoving = false;
                    boardedTime = 0f;
                }
            }
            else if (body.simulated)
            {
                CheckDeparture();
            }

            CarryRiders(delta / Time.fixedDeltaTime);
        }

        /// <summary>Leaves when the player has stood on it, or when the player calls it from the other end.</summary>
        private void CheckDeparture()
        {
            if (riders.Count == 0)
            {
                hasRidden = false;
                boardedTime = 0f;
                isMoving = IsCalled();
                return;
            }

            if (hasRidden)
            {
                return;
            }

            boardedTime += Time.fixedDeltaTime;

            if (boardedTime >= rideDelay)
            {
                isMoving = true;
                hasRidden = true;
            }
        }

        /// <summary>True when the player waits near the other stop.</summary>
        private bool IsCalled()
        {
            float toOtherEnd = Vector2.Distance(player.position, target);
            return toOtherEnd <= callRadius && toOtherEnd < Vector2.Distance(player.position, body.position);
        }

        /// <summary>Gives every rider the platform's velocity. Releases them if the platform is switched off.</summary>
        /// <param name="velocity">The platform's velocity this step.</param>
        private void CarryRiders(Vector2 velocity)
        {
            riders.RemoveWhere(rider => rider == null);

            foreach (PlayerController rider in riders)
            {
                rider.PlatformVelocity = body.simulated ? velocity : Vector2.zero;
            }

            if (!body.simulated)
            {
                riders.Clear();
            }
        }

        /// <summary>Starts or stops carrying the player depending on whether they stand on top.</summary>
        /// <param name="collision">The contact with the other object.</param>
        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.gameObject.TryGetComponent(out PlayerController rider))
            {
                return;
            }

            bool isOnTop = collision.collider.bounds.min.y >= platformCollider.bounds.max.y - TopTolerance;

            if (isOnTop)
            {
                riders.Add(rider);
            }
            else
            {
                Release(rider);
            }
        }

        /// <summary>Stops carrying the player when they leave the platform.</summary>
        /// <param name="collision">The contact that ended.</param>
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent(out PlayerController rider))
            {
                Release(rider);
            }
        }

        /// <summary>Removes a rider and stops adding speed to it.</summary>
        /// <param name="rider">The player to release.</param>
        private void Release(PlayerController rider)
        {
            rider.PlatformVelocity = Vector2.zero;
            riders.Remove(rider);
        }

        /// <summary>Draws the path in the Scene view when the platform is selected.</summary>
        private void OnDrawGizmosSelected()
        {
            Vector2 start = Application.isPlaying ? pointA : (Vector2)transform.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(start, start + travel);
            Gizmos.DrawWireSphere(start + travel, 0.2f);
        }
    }
}