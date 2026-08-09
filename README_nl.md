# AA M1 - Update: Spawning, minimap, audio manager and prefab creator

Ik heb de volgende gameplay features toegevoegd op branch `aa-m1`:

Toegevoegd:
- Assets/Scripts/EnemySpawner.cs — eenvoudige spawner die tot `maxEnemies` enemies in leven houdt en ze op interval respawnt.
- Assets/Scripts/MissionTrigger.cs — trigger component (isTrigger collider) dat missies start of completeert bij binnenkomst van de speler.
- Assets/Scripts/MinimapFollow.cs — klein script voor een orthographic minimap camera die de speler volgt.
- Assets/Scripts/AudioManager.cs — singleton audio helper (play SFX/music).
- Assets/Tools/AAProcedural/Editor/PrefabCreatorEditor.cs — Editor menu (AA → Create Default Prefabs) maakt prototype prefabs: AA_Projectile & AA_Enemy.

Snelle test instructies:
1. Open Unity en schakel branch `aa-m1` in.
2. Menu AA -> Create Default Prefabs — dit maakt twee prefabs onder Assets/Prefabs.
3. Maak een scene:
   - Compose via AA → Scene Composer
   - Voeg een Player (Capsule) met PlayerController
   - Maak Weapon asset en wijs Assets/Prefabs/AA_Projectile.prefab aan
   - Maak een EnemySpawner in de scene, wijs Assets/Prefabs/AA_Enemy.prefab en creëer child empty GameObjects als spawnPoints
   - Voeg a Canvas + Text en MissionTrackerUI, voeg MissionTrigger colliders in de level waar nodig
   - Voeg an AudioManager GameObject with two AudioSources and hook them
4. Play en test: enemies should spawn, you can fire projectiles and kill them; missions can be started/completed via triggers; minimap camera follows player (set camera to Orthographic and set culling mask as desired).

Als je wilt kan ik nu:
- direct een playable build maken en uploaden (win64) voor snelle playtests, of
- verder bouwen: recoil/weapon polish, hit feedback & SFX, mission wiring and spawn balancing, or
- open a PR so you can review & merge.

Zeg kort wat je wil: "build" (playable), "ga verder M1" (meer features), of "open PR" (review).