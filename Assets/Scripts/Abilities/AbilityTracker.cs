using System;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class AbilityTracker : MonoBehaviour
    {
        private readonly Dictionary<string, AbilityEntry> ownedAbilities = new Dictionary<string, AbilityEntry>();
    
        public void AddAbility(UpgradeData data, GameObject abilityObject)
        {
            string key = data.upgradeName;
            
            if (ownedAbilities.ContainsKey(key))
            {
                if (ownedAbilities[key].AbilityObject != null)
                {
                    Destroy(ownedAbilities[key].AbilityObject);
                }
            }
            
            ownedAbilities[key] = new AbilityEntry
            {
                Data = data,
                AbilityObject = abilityObject
            };
        }
    
        public bool HasAbility(string upgradeName, int level)
        {
            return ownedAbilities.ContainsKey(upgradeName) && 
                   ownedAbilities[upgradeName].Data.level == level;
        }
    
        public AbilityEntry GetAbility(string upgradeName)
        {
            return ownedAbilities.GetValueOrDefault(upgradeName);
        }
        
        public void DisableAllAbilities()
        {
            foreach (var entry in ownedAbilities.Values)
            {
                if (entry.AbilityObject)
                {
                    entry.AbilityObject.SetActive(false);
                }
            }
        }
    }
}

[Serializable]
public class AbilityEntry
{
    public UpgradeData Data;
    public GameObject AbilityObject;
}