# Week 13

## Overview
Lorenzo added a Safe Area that disables the enemy spawner and made the health pack spawn in a random location.
Matias added three new npcs with unique dialogue.

## Matias' Changes:

### Dialogue.cs
Fixed the Coroutine bugs present in the lecture code, the dialogue cuts off when leaving the npc and restarts when interacting again.

## Lorenzo's Changes:

### SafeArea.cs
Turns on/off the enemy spawner when entered/exited respectfully.

### SpawnEnemy.cs
Fixed Coroutine to work with the "isSpawning" boolean being dynamically changed.

### HealthPack.cs
Made the Health Pack spawn in a random spot when the scene starts using Random.Range(min, max)

### 

## Playthrough Video Link: 
https://youtu.be/a-q_FmN-wK8