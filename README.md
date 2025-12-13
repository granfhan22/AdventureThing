🗡️ 2D Action Platformer Game (Unity 2D)
<img width="668" height="369" alt="image" src="https://github.com/user-attachments/assets/f00b97c8-5c97-42a6-a6f8-ce7c00391ef4" />


A 2D Action Platformer game built with Unity 2022 LTS (or later) using C# scripting.
Players control a character to run, jump, wall-slide, roll, attack enemies, collect coins, and interact with NPCs through dialogue while surviving continuous enemy spawns.

This project was developed as a complete, playable mini-game to demonstrate proficiency in Unity 2D gameplay programming, clean C# architecture, and real-time game logic implementation.

✨ Features

Player movement: run, jump, wall slide, roll

Two attack types (light & heavy attacks)

Enemy AI with patrol, chase, and attack behaviors

Enemy attack cooldown and damage system

Health system with heart-based UI

Coin drop & collection system

NPC interaction with dialogue system (TextMeshPro)

Enemy spawner with cooldown & max enemy limit

Game Over and retry system

Animation-driven combat & interactions

Modular and extendable C# scripts

🎮 Gameplay Preview
	<img width="677" height="370" alt="image" src="https://github.com/user-attachments/assets/7a55ad56-501b-4b6e-b659-cf19a70447f4" />
	<img width="673" height="359" alt="image" src="https://github.com/user-attachments/assets/4ffc00b1-0681-45cf-a46b-05c6bf24006c" />

🧠 Technical Highlights

Rigidbody2D-based movement & physics

Distance-based enemy AI logic (chase / attack range)

Raycast-based ground and edge detection

OverlapCircle hit detection for melee combat

Coroutine-friendly animation flow

Animator-driven state control

Centralized GameManager for game state handling

Clean separation between Player, Enemy, NPC, and Core systems

Easy to extend (skills, weapons, boss fights, new enemies)

🎮 Controls

A / D or ← / → – Move

Space – Jump

Q – Roll

Left Mouse Button – Light Attack

Right Mouse Button – Heavy Attack

E – Interact with NPC / Dialogue

▶️ How to Run

Clone the repository

git clone https://github.com/yourusername/2D-Action-Platformer-Unity.git


Open the project in Unity 2022.3 LTS or newer

Open the scene

Assets/Scenes/SampleScene.unity


Press Play to start the game

⚙️ Requirements

Unity 2022.3 LTS or later

No external packages required

Uses built-in Unity systems (Animator, Physics2D, UI, TextMeshPro)
