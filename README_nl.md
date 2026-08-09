# AA M1 - Update: Automated project & test scene creator

Added an Editor utility `AA/Setup Project and Scene` which:
- Creates prototype prefabs (AA_Projectile, AA_Enemy, AA_Player, AA_HUD, AA_AudioManager)
- Creates a default Weapon asset (Assets/Weapons/DefaultWeapon.asset)
- Creates a test scene (Assets/Scenes/AA_TestScene.unity) with player, spawn points, EnemySpawner, MissionSystem and HUD

How to run in Unity:
1. Open the project in Unity 2022.3.62f3 and switch to branch `aa-m1`.
2. In the top menu choose: AA -> Setup Project and Scene
3. Wait for the console message "AA setup complete — prefabs, weapon and test scene created." then open Assets/Scenes/AA_TestScene.unity
4. Press Play to test the basic gameplay loop.

This speeds up initial playtesting — I will now continue polishing combat, SFX, missions and create a playable build unless you tell me to pause. (Jack Ellis is used as protagonist name.)
