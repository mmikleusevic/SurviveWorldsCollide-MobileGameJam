using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceUI : MonoBehaviour
{
    [SerializeField] private Image experienceFillImage;

    private void OnEnable()
    {
        ExperienceSystem.Instance.OnExperienceChanged += UpdateBar;
    }

    private void OnDisable()
    {
        ExperienceSystem.Instance.OnExperienceChanged -= UpdateBar;
    }
    
    private void UpdateBar(int current, int max)
    {
        Debug.Log($"{current}/{max}");
        experienceFillImage.fillAmount = (float)current / max;
    }
}
