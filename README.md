Project: Low‑Poly Firewatch‑style demo (first‑person exploration)
Aanbevolen Unity: 2021.3 LTS of 2022.3 LTS

Nieuwe instructie (automatisch scene‑builder):
- Open je Unity project (of maak een nieuw 3D project).
- Open het menu LowPoly -> Setup Firewatch Demo. Dit maakt en slaat een scene op Assets/Scenes/MainScene.unity met Ground, Player, Camera, Environment en voorbeeld‑prefabs.
- Druk Play om de demo te testen.

Oude handmatige stappen (voor referentie):
(De volledige handmatige setup staat hieronder voor het geval je liever zelf opbouwt — maar met de builder hoef je dat niet meer handmatig te doen.)

Stap 0 — nieuw project
- Maak een nieuw 3D Unity project (optioneel: URP template).
- Sla scene op als "MainScene".

Stap 1 — folders
Maak deze mappen in Assets:
- Assets/Scenes
- Assets/Scripts
- Assets/Prefabs
- Assets/Materials
- Assets/Models (optioneel)
- Assets/Textures (optioneel)

Stap 2 — Ground
- GameObject -> 3D Object -> Plane. Naam: Ground.
- Scale: 10,0.1,10 (of naar gewenst).
- Layer: Ground (maak nieuwe layer "Ground").
- Maak nieuw materiaal (Assets/Materials/Ground.mat) met kleur (donkergroen/oker) en assign.

Stap 3 — Player
- GameObject -> 3D Object -> Capsule. Naam: Player.
- Voeg component CharacterController toe.
- Voeg Tag "Player" toe en selecteer voor de capsule.
- Voeg child Camera: rechtermuisklik Player -> Camera. Positioneer op y ~1.6.
- Maak empty child object GroundCheck (positie net onder voeten).
- Voeg script MouseLook.cs op Camera, stel playerBody = Player transform.
- Voeg script PlayerController.cs op Player, stel groundCheck = GroundCheck transform, groundMask = LayerMask "Ground".

Stap 4 — Prefabs (bomen/rotsen/collectables)
- Maak simpele prefabs:
  - Tree: Cylinder (trunk, brown) + Sphere (leaves, green) als children onder empty GameObject "TreePrefab".
  - Rock: Sphere, zet material grijs/bruinig, no smooth = acceptabel.
  - Collectable: Cube of small Cylinder met opvallende kleur; voeg Collider (isTrigger = true) en script Collectable.cs.
- Zet prefabs in Assets/Prefabs.

Stap 5 — Spawner
- Maak empty GameObject "Environment" op 0,0,0 en voeg LowPolySpawner.cs toe.
- Vul prefabs lijst met TreePrefab en RockPrefab, spawnCount ~80, radius ~45, groundMask = Ground layer.

Stap 6 — GameManager & HUD
- Maak empty GameObject "GameManager" en voeg GameManager.cs toe.
- Maak Canvas -> Screen Space Overlay, voeg UI Text (Notities) en UI Text (Message).
- Maak HUDController.cs component op Canvas en koppel de tekstvelden.
- Zet GameManager.hud = Canvas HUDController instance.
- Zet GameManager.totalCollectables = aantal Collectable prefabs die je spawn (of handmatig op de scene).

Stap 7 — Physics & Layers
- Zorg Ground layer is correct en GroundMask in scripts bevat Ground.
- Zorg alle environment prefabs hebben colliders (MeshCollider/Primitive Collider).

Stap 8 — Input
- Dit gebruikt het oude Input-system: Horizontal/Vertical, Mouse X/Y, Jump.

Stap 9 — Play & Test
- Druk Play. Gebruik WASD om te lopen, muis om te kijken, Spatie om te springen.
- Raak collectables aan om ze te verzamelen en HUD te updaten.
