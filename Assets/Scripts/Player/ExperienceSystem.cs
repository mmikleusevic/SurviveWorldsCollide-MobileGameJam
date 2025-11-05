using System;
using Managers;
using UnityEngine;

public class ExperienceSystem : MonoBehaviour
{
    public event Action<int, int> OnExperienceChanged;
    public static ExperienceSystem Instance { get; private set; }

    [SerializeField] private AudioClip levelUpSound;
    
    [SerializeField] private int baseExperienceToLevel = 100;
    [SerializeField] private float xpGrowthRate = 1.5f;

    private int currentLevel = 1;
    private int currentExperience;
    private int experienceToNextLevel;

    private void Awake()
    {
        Instance = this;
        experienceToNextLevel = baseExperienceToLevel;
    }

    private void Start()
    {
        OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);
    }

    public void AddExperience(int experience)
    {
        currentExperience += experience;
        OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);

        if (currentExperience < experienceToNextLevel) return;
        
        LevelUp();
    }
    
    private void LevelUp()
    {
        SoundManager.Instance.PlaySfx(levelUpSound);
        
        currentExperience -= experienceToNextLevel;
        OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);
        
        currentLevel++;
        experienceToNextLevel = Mathf.RoundToInt(baseExperienceToLevel * Mathf.Pow(xpGrowthRate, currentLevel - 1));
        
        UpgradeManager.Instance.ShowUpgradePanel();
    }
}
