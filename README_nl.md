# AA M1 - Update: Weapon integration and player firing component

Ik heb de volgende wijzigingen toegevoegd op branch `aa-m1` om wapens, recoil en sfx beter te integreren:

- PlayerController.cs: bij fire (linkermuis) zoekt het nu naar een PlayerWeapon component op dezelfde GameObject; als die bestaat roept PlayerWeapon.Fire(currentWeapon) aan. Dit voorkomt dat ScriptableObject weapon zelf moet weten van spelercomponenten.

- WeaponFramework.cs: uitgebreid met twee nieuwe velden:
  - AudioClip shotSFX
  - float recoilPitch, recoilYaw
  De Fire(Vector3,Vector3) blijft beschikbaar als fallback en zet projectile.damage indien Projectile component aanwezig.

- Nieuwe component: Assets/Scripts/PlayerWeapon.cs
  - Instantiate projectiles, zet Projectile.damage en Rigidbody.velocity.
  - Speel weapon.shotSFX via AudioManager.
  - Trigger recoil via WeaponRecoil component (optioneel).

Test stappen (snelle check in Unity):
1) Zorg dat in de scene de Player GameObject een PlayerController heeft (zoals eerder). Voeg nu ook component PlayerWeapon en WeaponRecoil aan de Player.
2) Stel PlayerWeapon.muzzleTransform (optioneel) naar de camera or a child transform in front of the player. Wijs defaultWeapon in PlayerWeapon if you want.
3) Maak of open een Weapon asset (Assets -> Create -> AA -> Weapon) en zet projectilePrefab to Assets/Prefabs/AA_Projectile.prefab (of another prefab). Assign shotSFX if you have audio.
4) Assign PlayerController.currentWeapon to that Weapon or rely on PlayerWeapon's defaultWeapon.
5) Play and left-click to fire. You should see projectiles spawn, hear SFX (if assigned) and camera recoil if WeaponRecoil is attached.

Wil je dat ik automatisch maak en comitte:
- a Projectile prefab with Rigidbody and Projectile script, en
- a Player prefab with PlayerController, PlayerWeapon, WeaponRecoil and HitFeedback prewired
dan maak ik die prefabs en assets en commit ze in aa-m1. Antwoord "prefabs" en ik voeg ze toe.
