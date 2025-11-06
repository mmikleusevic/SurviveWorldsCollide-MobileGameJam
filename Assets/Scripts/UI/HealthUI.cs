using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private Image healthFillImage;
        [SerializeField] private PlayerHealth playerHealth;
        
        private void OnEnable()
        {
            if (playerHealth) playerHealth.OnHealthChanged += UpdateBar;
        }

        private void OnDisable()
        {
            if (playerHealth) playerHealth.OnHealthChanged -= UpdateBar;
        }
    
        private void UpdateBar(float current, float max)
        {
            healthFillImage.fillAmount = current / max;
        }
    }
}