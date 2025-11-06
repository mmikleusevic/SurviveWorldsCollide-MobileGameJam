using System;
using Managers;
using UnityEngine;
using Random = UnityEngine.Random;

public class ExperiencePickup : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] ExperienceSprites;
    [SerializeField] private AudioClip experienceSound;
    
    private int xpAmount;

    public void Initialize(int xpAmount)
    {
        this.xpAmount = xpAmount;
        int spriteIndex = Random.Range(0, ExperienceSprites.Length);
        spriteRenderer.sprite = ExperienceSprites[spriteIndex];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        int chance = Random.Range(1, 6);
        if (chance == 1) SoundManager.Instance.PlaySfx(experienceSound);
        ExperienceSystem.Instance.AddExperience(xpAmount);
        gameObject.ReturnObjectToPool();
    }
}