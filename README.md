# Colony Simulation

Colony-style simulation prototype in Unity where chickens and villagers interact with the environment using behaviour trees, NavMesh and simple survival/resource mechanics.

## Unity version
Tested with **Unity 2022.3.62f2 (LTS)**.

## Overview
Chickens and villagers move around the world, search for food, gather resources and deliver them to storage.  
Their actions are driven by **Behaviour Trees** (Behavior Designer), basic stats (fullness/energy) and simple world rules.

The simulation models a small autonomous ecosystem:
- chickens eat bushes, lose energy over time and can reproduce;
- villagers gather wood and meat, bring resources to storage and eat to survive;
- bushes regrow and cultivated bushes can respawn from planting boxes.

## Controls
- **WASD** – camera panning  
- **Mouse wheel** – zoom  
- **Time Scale slider** – adjust simulation speed  

## Features
- Behaviour-tree-driven agents (chickens and villagers)  
- Simple colony loop: search → gather → deliver → survive  
- Chickens with eating, reproduction and stat mutation (speed, detection range)  
- Villagers that chop trees, hunt chickens and use storage resources  
- Growable bushes and respawnable cultivated bushes  
- Destroyable environment objects (trees, bushes)  
- NavMesh-based movement and obstacle avoidance  
- Simple UI showing colony statistics

## Credits

- Free Characters — HONETi  
- Chicken Model — Meshtint Studio  
- Wood Icon — Nikita Golubev  
- RPG Poly Pack (Lite) — Gigel  
- Meat Icon — Freak  
- Heart Icon — Vitaly Gorbachev
