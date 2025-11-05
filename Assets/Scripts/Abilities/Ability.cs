using UnityEngine;

namespace Player
{
    public abstract class Ability : MonoBehaviour
    {
        public abstract string AbilityName { get; protected set; }
        public abstract int Level { get; protected set; }
        
        public abstract void Initialize(UpgradeData upgradeData);
        public abstract void Destroy();
    }
}