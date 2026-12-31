# CustomizeLib.MelonLoader 4.3.0-ml.2

Compatibility update for **PvZ Fusion 4.3** and **MelonLoader 0.7.3** (IL2CPP / .NET 6).

- Updated to the native 4.3 game assemblies and APIs.
- Custom plant cards now use the game's native Sandbox categories, search and pagination.
- Updated Almanac and skill registration compatibility; fixed initialization in the hidden MelonLoader console.

Close the game, remove older CustomizeLib DLLs, then extract `CustomizeLib.MelonLoader.dll` into `Mods`. Keep external skins in `Mods/Skin`. Do not load the BepInEx edition alongside the MelonLoader edition. Older consumer mods may need their own 4.3 update.

Built against Fusion 4.3 and exercised with PvZ Fusion+ 1.7.0 in a separate game installation. Not every consumer mod has been tested.

## Français

Mise à jour de compatibilité pour **PvZ Fusion 4.3** et **MelonLoader 0.7.3**.

- Adaptation aux assemblies et API natives 4.3.
- Les cartes personnalisées utilisent les catégories, la recherche et la pagination natives du Sandbox.
- Compatibilité de l'Almanach et des compétences mise à jour ; correction de l'initialisation lorsque la console MelonLoader est masquée.

Fermez le jeu, retirez les anciennes DLL et extrayez `CustomizeLib.MelonLoader.dll` dans `Mods`. Conservez `Mods/Skin`. Les anciens mods peuvent nécessiter leur propre mise à jour 4.3.

Original CustomizeLib: Infinite75. MelonLoader port: Hubtech280.