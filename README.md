## Credits

Game jam project developed with 
[@DeMartiniAntonio](https://github.com/DeMartiniAntonio).

Original repository:
https://github.com/emil2998/MobileGameJam

[Gameplay video](https://youtu.be/5iTxpl0CdHc)

The theme of the Game Jam was Chaos, and how better to display the chaos than with a huge number of enemies and things on your screen.

# 2D Survivor-Style Action Game

A **2D action survival game inspired by Vampire Survivors**, where the player must fight waves of enemies, collect experience orbs, and grow stronger by unlocking powerful abilities in order to defeat the final boss.

The gameplay focuses on **simple controls, constant movement, and progressive power growth**, creating a fast-paced and engaging experience.

---

## Gameplay Overview

The player fights against **multiple waves of enemies** while collecting **experience orbs** dropped by defeated enemies.

These orbs allow the player to **level up and select new abilities**, gradually becoming stronger until they are powerful enough to **defeat the boss**.

Key gameplay loop:

1. Defeat enemies
2. Collect experience orbs
3. Level up
4. Choose stronger abilities
5. Survive long enough to defeat the boss

---

## Features

### Enemies
- **5 different enemy types**
- Each enemy has **unique animations**
- Some enemies are **melee attackers**
- Some enemies are **ranged attackers**
- A **boss enemy** with **special abilities**

### Abilities
- **10 different abilities** to choose from
- Abilities allow the player to progressively become stronger
- Ability selection happens when leveling up

### Animation
- All characters and enemies are **animated in 4 directions**
  - Up
  - Down
  - Left
  - Right

### Experience System
- Enemies drop **experience orbs**
- Picking up orbs increases the player's experience
- Leveling up allows players to **unlock stronger abilities**

---

## Performance Optimizations

To ensure smooth gameplay and efficient memory usage, the game uses **object pooling** for frequently spawned objects:

- Enemies
- Experience orbs
- Abilities

This prevents excessive instantiation and destruction during gameplay.

---

## Sound Design

To avoid overwhelming the player with constant audio spam:

- **Every 5th enemy defeated triggers a sound effect**
- **Every 5th orb pickup triggers a sound effect**

This creates a balanced and satisfying audio feedback system.

---

## Objective

Survive enemy waves, collect experience, upgrade your abilities, and **become strong enough to defeat the boss**.
