using UnityEngine;

namespace AfterLife.Data
{
    /// <summary>Everything the game needs to know about one level.</summary>
    [CreateAssetMenu(fileName = "NewLevelData", menuName = "AfterLife/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Level")]
        [Tooltip("Unique, never-changing ID stored in the save file.")]
        [SerializeField]
        private string levelId;

        [Tooltip("Name shown to the player.")]
        [SerializeField]
        private string displayName;

        [Tooltip("Exact name of the scene file, which must be in the build's scene list.")]
        [SerializeField]
        private string sceneName;

        [Tooltip("Number of orbs placed in this level's scene.")]
        [SerializeField, Min(0)]
        private int orbCount;

        /// <summary>The stable ID of this level.</summary>
        public string LevelId => levelId;

        /// <summary>Name shown to the player.</summary>
        public string DisplayName => displayName;

        /// <summary>Exact name of the level's scene.</summary>
        public string SceneName => sceneName;

        /// <summary>Number of orbs placed in the level.</summary>
        public int OrbCount => orbCount;
    }
}