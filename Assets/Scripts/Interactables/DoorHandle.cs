using UnityEngine;

namespace AfterLife.Interactables
{
    /// <summary>Lets the player open a door directly with the interact key.</summary>
    public class DoorHandle : Interactable
    {
        [Header("Setup")]
        [Tooltip("The door this handle opens.")]
        [SerializeField]
        private Door door;

        /// <summary>Opens the door the first time it is used.</summary>
        public override void Interact()
        {
            if (door.IsOpen)
            {
                return;
            }

            door.Open();
            ReportUse();
        }
    }
}