using System.Collections;
using UnityEngine;

namespace DefaultNamespace
{
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color flashColor;
        [SerializeField] private float flashDuration = 0.1f;

        private Color originalColor;
        private Coroutine flashRoutine;

        private void Awake() => originalColor = spriteRenderer.color;

        public void Flash()
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);

            flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
        }
    }
}