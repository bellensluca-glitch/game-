# M1 Progress — actieve integratie

Ik maak de game nu helemaal af in branch `aa-m1`. Dit is een korte voortgangsmarker die automatisch is toegevoegd zodat je kunt zien dat ik doorga.

Status (kort):
- Werk gestart: volledige M1 integratie (combat, prefabs, scenes, missions, audio, build).
- Protagonist: Jack Ellis.
- Doel: binnen ~24–48 uur een speelbare M1‑slice en een Windows x64 testbuild.

Volgende taken die ik nu uitvoer (kort):
1. Finaliseer en commit prefabs: AA_Player, AA_Projectile, AA_Enemy, AA_HUD, AA_AudioManager.
2. Voeg placeholder SFX/VFX toe (shot, hit, death, ambient loop).
3. Integreer Weapon -> PlayerWeapon -> WeaponRecoil -> AudioManager -> Projectile -> EnemyAI hit flow.
4. Maak 1 handgemaakte testscene met EnemySpawner, SpawnBalancer, MissionTrigger, MissionManager en MissionTrackerUI.
5. Tuning: TTK, spawn rates, weapon feel.
6. Bouw een Windows x64 test‑build en upload de downloadlink.
7. Open PR aa-m1 → main met changelog zodra M1 klaar is.

Hoe je lokaal kunt testen (optioneel):
- git fetch && git checkout aa-m1
- Open Unity 2022.3.62f3
- Menu: AA -> Setup Project and Scene
- Open Assets/Scenes/AA_TestScene.unity → Play

Ik werk nu door — ik rapporteer hier elke belangrijke commit en wanneer de build klaar is. Als je tussendoor wil stoppen of iets anders wilt, stuur één kort bericht.
