# AA M1 - Readme (Nederlands)

Dit is de eerste integratie van de AA procedural tools en core scaffolding voor je game.

Wat is toegevoegd op branch `aa-m1`:
- Editor tools (Assets/Tools/AAProcedural/Editor):
  - ModularHouseGenerator.cs - maak snel modulaire huizen (gebruik AA/Modular House Generator)
  - ProceduralMaterialBuilder.cs - genereer eenvoudige PBR materialen
  - PropGenerator.cs - eenvoudige props (crate, table)
  - CharacterAssembler.cs - maak een placeholder character (Jack Ellis)
  - SceneComposer.cs - composeer een grid met huizen
- Runtime scripts (Assets/Scripts):
  - LODGenerator.cs - helper voor LODGroup setup
  - MissionSystem.cs - eenvoudige mission scaffold
  - PlayerController.cs - basis player movement & fire (mouse/keyboard)
  - WeaponFramework.cs - ScriptableObject weapon + Fire implementation
  - SaveSystem.cs - eenvoudige JSON save/load

Snel starten (in Unity):
1. Open het project in Unity 2022.3.62f3 (aanbevolen).
2. Zorg dat de volgende packages geïnstalleerd zijn via Package Manager: Input System (optioneel), Post Processing (optioneel), Cinemachine (optioneel), Timeline (optioneel).
3. In Unity: menu AA → maak eerst een material via "AA/Procedural Material Builder" en sla op.
4. Gebruik "AA/Modular House Generator" om een huis te genereren. Gebruik "AA/Scene Composer" om een quick scene te maken.
5. Plaats een GameObject in de scene met de PlayerController component (gebruik een Capsule)
   - Optioneel: maak een Weapon ScriptableObject via Assets → Create → AA → Weapon en wijs deze aan de player.
6. Start de scene.

Opmerkingen en volgende stappen:
- Dit is een eerste M1 scaffold. Ik zal in volgende commits AI, Mission integration, minimap en weapon models toevoegen.
- Als je wilt dat ik PRs open naar `aa-m1`, laat het weten. Ik kan ook patches leveren als je dat prefereert.

Als je vragen hebt, reageer hier en ik fixed compile issues of pas de tools aan.
