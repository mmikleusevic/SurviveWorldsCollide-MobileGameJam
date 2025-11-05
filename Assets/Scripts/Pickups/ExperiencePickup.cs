using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class ExperiencePickup : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] xpSprites;
    
    private float xpAmount;

    public void Initialize(float xpAmount)
    {
        this.xpAmount = xpAmount;
        int spriteIndex = Random.Range(0, xpSprites.Length);
        spriteRenderer.sprite = xpSprites[spriteIndex];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player.Player player))
        {
            //TODO use in experience system
           Debug.Log($"Player gained {xpAmount} XP");
            Destroy(gameObject);
        }
    }
}
