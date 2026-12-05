using UnityEngine;
using AfterLife.Data;
using AfterLife.Dimensions;

namespace AfterLife.Interactables
{
    /// <summary>
    /// A lever the player can flip back and forth. Turning it on raises one channel, turning it off raises another.
    /// </summary>
    public class ToggleSwitch : Interactable
    {
        [Header("Setup")]
        [Tooltip("Unique, never-changing ID used by the save system.")]
        [SerializeField]
        private string uniqueId;
        [Tooltip("The channel raised when the lever is turned on.")]
        [SerializeField]
        private GameEventChannel onChannel;
        [Tooltip("The channel raised when the lever is turned off.")]
        [SerializeField]
        private GameEventChannel offChannel;
        [Tooltip("Plays the lever animation.")]
        [SerializeField]
        private DimensionAnimation visual;

        /// <summary>The stable ID of this lever.</summary>
        public string UniqueId => uniqueId;

        /// <summary>True while the lever is on.</summary>
        public bool IsOn { get; private set; }

        /// <summary>Flips the lever each time the player uses it.</summary>
        public override void Interact()
        {
            SetState(!IsOn);
            ReportUse();
        }

        /// <summary>Sets the lever, plays the animation and raises the matching channel.</summary>
        /// <param name="isOn">True for on, false for off.</param>
        public void SetState(bool isOn)
        {
            IsOn = isOn;
            visual.Show(isOn);
            GameEventChannel channel = isOn ? onChannel : offChannel;

            if (channel != null)
            {
                channel.Raise();
            }
        }
    }
}