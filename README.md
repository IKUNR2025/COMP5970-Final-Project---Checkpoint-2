# Tower Guardian Defense

## COMP5970 Final Project - Checkpoint 1

Tower Guardian Defense is a 3D tower defense game made in Unity. The player controls a guardian character and protects a central crystal tower from monster enemies. In this checkpoint, the game includes a basic playable scene, player movement, camera follow, UI, enemies, shooting, tower attack, gold, NPC interaction, upgrades, and background music.

## Features

* 3D defense map
* Player movement with WASD or arrow keys
* Camera follow system
* Central crystal tower and base zone
* Enemy gate and wall layout
* Three enemy dummy targets
* Player shooting system
* Enemy health system
* Gold reward when enemies are defeated
* UI for gold, objective, and interaction text
* Crystal tower area attack
* NPC merchant interaction
* Upgrade system for speed and bullet damage
* Background music

## Controls

* WASD / Arrow Keys: Move
* Space: Shoot
* E: Buy upgrade near the merchant
* G: Add test gold for checkpoint testing

## Gameplay

The player moves around a small 3D defense map and protects the crystal tower. The player can shoot enemies with energy bullets. When enemies are defeated, they disappear and give gold.

When the player moves close to the base zone, the crystal tower becomes active and automatically uses an area attack on nearby enemies. The player can also interact with the merchant NPC and spend gold to buy an upgrade. The upgrade increases player speed and bullet damage.

## Main Systems

### Player

The player can move with the keyboard and shoot bullets with Space.

### Enemy

Enemies have health. They take damage from player bullets and the crystal tower. When their health reaches zero, they are destroyed and give gold.

### Crystal Tower

The crystal tower activates when the player is close to the base. It automatically attacks enemies in range and deals area damage.

### Merchant NPC

The merchant lets the player buy an upgrade by pressing E. The upgrade costs gold and improves the player.

### UI

The UI shows the player’s gold, current objective, and interaction messages.

### Audio

The game has background music. The music was created using AI.

## Planned Features

* Monster waves
* Tower health
* Game over system
* More enemies
* More upgrades
* Defensive buildings
* Better visual effects
* Start menu and restart system

## External Assets

The background music was created using AI. Other current objects are made with Unity primitive objects and placeholder materials.
