# AA M1 - Update: Combat polish & HUD

Ik heb combat polish scripts, HUD and balancing helpers toegevoegd to branch `aa-m1`:

Toegevoegd bestanden:
- Assets/Scripts/WeaponRecoil.cs — eenvoudige camera recoil helper.
- Assets/Scripts/HitFeedback.cs — screen flash & shake for hits.
- Assets/Scripts/HUDManager.cs — minimal HUD for HP and active mission.
- Assets/Scripts/SpawnBalancer.cs — helper to tune spawner rates by difficulty.
- Assets/Scripts/MissionManager.cs — connects MissionSystem with MissionTrackerUI.

Wat ik gedaan heb:
- Deze scripts zijn kleine, non-invasive components intended to be attached in your prototype scene.
- Weapon.Fire() can call WeaponRecoil.TriggerRecoil() and AudioManager.PlaySFX() and HitFeedback.PlayHit() when hitting an enemy.

Volgende stappen (aanbevolen):
1) Ik kan integreren: modify WeaponFramework.Fire() to spawn projectile prefab and call recoil/sfx/hitfeedback centrally.
2) Add SFX placeholders (gunshot, hit, death) and a basic music loop.
3) Create a playable Windows build for quick playtesting.

Wil je dat ik direct:
- "integrate" — pas de WeaponFramework aan om recoil/sfx/hitfeedback te triggeren en maak prefab+audio assets, of
- "build" — maak een Windows build met current features,
- of "open PR" — open een pull request zodat je alles kan reviewen?
