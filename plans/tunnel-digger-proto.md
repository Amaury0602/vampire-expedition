# Tunnel Digger — Proto (systèmes de base)

## Contexte
Concept issu de la discussion (noté en Session 24 dans `brainstorm/idees.md`, step 0) : incremental en side-scroll pixel art. Un gobelin part de sa maison à gauche, monte dans une foreuse et creuse un tunnel vers la droite. La foreuse = un châssis (A/D) + un bras articulé terminé par une **roue de forage** pilotée à la souris, comme Bucket Crusher. Carburant épuisé → fondu → retour à la maison → améliorations → nouvelle run, sur un tunnel régénéré.

Question de proto : **« Déplacer le bras à la souris et sentir la roue mordre les blocs est-il jouissif en 30 s, avant toute amélioration ? »**

Hors périmètre : poursuite, équipage, pannes, ennemis, thème Dracula, sauvegarde des améliorations, streaming par chunks, particules et sons.

## Décisions
- **Branche** : commit du WIP `spin-hero` (« WIP spin-hero »), puis `git switch -c tunnel-digger`.
- **Même schéma que SpinHero** : `Boot.unity` inchangée + composant `DiggerBoot` (on désactive `SpinHeroBoot`). Scène `Scenes/TunnelDigger.unity` en build index 3. Namespace `TunnelDigger`, dossier `Scripts/TunnelDigger/`. Accès global `DiggerGame` (statique) + `DiggerLevel` (MonoBehaviour).
- Pas de `CombatClock`. Physique 2D en `FixedUpdate`. Input : instance `PlayerInput` propre à `DiggerGame.Input` (créée dans `DiggerGame.Init`, pas d'`InitInputHandler`). Actions `Movement` (Axis 1D, A/D), `Jump` (hop de la foreuse), `Interact` (entrer). La visée souris reste lue en direct (`Mouse.current`).
- **Terrain** : blocs poolés (un GameObject par bloc, comme SpinHero). Le tunnel est entièrement généré à chaque run (longueur proto ~150 × 9 ≈ 1 300 blocs). Pas de streaming pour l'instant ; on le fera si les perfs l'exigent.
- **Tunnel régénéré à chaque run** (incremental classique) : seed aléatoire par run, loggée, ou fixe si `Seed ≠ 0`.
- **Châssis libre avec gravité** : `Rigidbody2D` dynamique, roule sur les blocs, tombe dans les trous creusés. Espace = petit saut (hop) pour remonter une marche d'un bloc et éviter de rester coincé.
- **Bras** : IK à 2 segments, épaule sur le châssis. La roue vise la souris, bornée à la portée (`ArmReach`). Elle se déplace vers la cible à `ArmSpeed`, ralentie (`_biteSlowdown`) quand elle mord des blocs : c'est la sensation de résistance. La roue ne bloque pas physiquement (pas de collider solide), elle meule.
- **Dégâts** : chaque `FixedUpdate`, `OverlapCircle` sous la roue (layer des blocs) → `Block.Hit(WheelDamage × dt)`. La résistance est un `float`.
- **Carburant** : baisse en continu (`FuelIdleDrain`/s), plus vite quand la roue meule (`FuelDrillDrain`/s). À 0, fin de run.
- **Or** : les blocs de minerai donnent de l'or à leur destruction → `Game.Economy.PlayerAccount` (`CurrencyType.Gold`, affiché par `ResourcesMenu`).
- **Améliorations** : SOs `UpgradeSettings` (stat, valeur par niveau, coût de base, croissance, niveau max). Niveaux en mémoire dans `DiggerGame.Upgrades` (pas de save). L'or reste persistant via Economy. Si on relance le Play, l'or est conservé mais les niveaux sont perdus : acceptable pour le proto.
- **Stats** : `DiggerSettings` (SO, valeurs de base) + somme des améliorations. `MoveSpeed`, `HopForce`, `ArmReach`, `ArmSpeed`, `WheelDamage`, `WheelRadius`, `FuelCapacity`, `FuelIdleDrain`, `FuelDrillDrain`.
- **Boucle de run** = une `Sequence` relancée à chaque fin : `PrepareRun` → `Fade(in)` → `Home` (menu d'améliorations, bouton Go) → `Run` (contrôles actifs jusqu'à la panne sèche) → `Fade(out)` → on recommence.
- **Distance** : `(x châssis − x début du tunnel) / CellSize`, affichée dans le HUD. Pas de record.
- **Caméra** : Cinemachine (déjà installé) suit le châssis. Réglage éditeur.

## Existant réutilisé
- `Scripts/Sequence` : `Sequence`, `Handler`, `InitInputHandler`, `InitEconomyHandler`, `InitMenusHandler`, `LoadSceneHandler`, `SetActiveSceneHandler`, `LoadLevelContext`.
- `Scripts/Pooling` : `Pooler`, `IPoolable`, `PooledObject`, `ComponentPoolExtensions`.
- `Core.Game.Economy` (`PlayerAccount.Add/TrySpend`, `CurrencyType.Gold`), `Menus.ResourcesMenu`, `MenuManager.Show/Hide/Get`.
- Patterns copiés de `Scripts/SpinHero/` (pas de dépendance) : `SpinGame` / `SpinLevel` / `SpinHeroBoot` / `SpinSequenceProvider`, `Map` (génération seedée et pondérée, cellule ↔ monde), `Block` (punch PrimeTween, or, release), `BlockSettings` / `BlockWeight`.
- PrimeTween pour le punch des blocs et le fondu.

## Approche

### Boot (`Scripts/TunnelDigger/`)
- `DiggerBoot` : `_menuDatabase`, `_menuRoot`, `_gameSceneBuildIndex = 3`, `_economy`. `Start` → `DiggerSequenceProvider.BootSequence(...).Start()`.
- `DiggerSequenceProvider` :
  - `BootSequence` = `InitInput` → `InitEconomy` → `InitMenus` → `LoadScene(3)` → `SetActiveScene` → `InitDiggerGameHandler`.
  - `RunSequence()` = `PrepareRunHandler` → `FadeHandler(false)` → `HomeHandler` → `RunHandler` → `FadeHandler(true)`.
- `InitDiggerGameHandler` : `DiggerGame.Init()`, `MenuManager.Show<ResourcesMenu>()`, `DiggerGame.StartRunLoop()`, `Continue()`.
- `DiggerGame` (statique) : `Level`, `IsInitialized`, `Upgrades` (`UpgradeState`), `Init()`, `StartRunLoop()` (crée `RunSequence`, et sur `Completed` relance une nouvelle séquence), `ResetStatics()`.
- `DiggerLevel` : `[field: SerializeField]` `DiggerSettings Settings`, `List<UpgradeSettings> Upgrades`, `Tunnel Tunnel`, `Digger Digger`, `Transform DiggerStartPosition`. `Init()` : `Tunnel.Init()`, `Digger.Init()`.

### Stats et améliorations (`Scripts/TunnelDigger/Stats/`)
- `DiggerStat` (enum) : `MoveSpeed, HopForce, ArmReach, ArmSpeed, WheelDamage, WheelRadius, FuelCapacity, FuelIdleDrain, FuelDrillDrain`.
- `DiggerSettings` (SO) : une valeur de base par stat (champs publics) + `GetBase(DiggerStat)`.
- `UpgradeSettings` (SO) : `public string Name; public DiggerStat Stat; public float ValuePerLevel; public int BaseCost = 10; public float CostGrowth = 1.5f; public int MaxLevel = 10;` + `GetCost(int level)`.
- `UpgradeState` : `Dictionary<UpgradeSettings, int>`, `GetLevel`, `CanBuy`, `TryBuy` (via `Game.Economy.PlayerAccount.TrySpend(Gold, cost)`), event `Changed`.
- `DiggerStats` (statique, helper) : `Get(DiggerStat)` = base + Σ (niveau × valeur) des améliorations de cette stat.

### Tunnel (`Scripts/TunnelDigger/Tunnel/`)
- `TunnelElement` (abstract MonoBehaviour) : `Vector2Int Coordinates`, `SetCoordinates`.
- `BlockSettings` (SO, `TunnelDigger/Block`) : `Name, Color, Indestructible, float Resistance, int Gold`.
- `BlockWeight` (`[Serializable]`) : `Block`, `Weight`.
- `TunnelLayer` (`[Serializable]`) : `public int StartColumn; public List<BlockWeight> Blocks;`
- `TunnelSettings` (SO) : `Length = 150, Height = 9, CellSize = 1, Seed, HouseColumns = 6, Block BlockPrefab, BlockSettings Bedrock, List<TunnelLayer> Layers`.
- `Block : TunnelElement, IPoolable` : `Setup`, `Hit(float)` (punch, et à 0 : or, `Tunnel.Remove`, `Release`), `IsDestroyed`.
- `Tunnel` : `Init()` (prewarm du pool), `Generate()` :
  - lignes 0 et `Height−1` + dernière colonne = `Bedrock` ;
  - intérieur plein, type pondéré selon la couche de la colonne ;
  - colonnes `< HouseColumns` vides sauf le bedrock du sol, pour la zone maison ;
  - `Clear()`, `CellToWorld`, `WorldToCell`, `StartX`, `GetDistance(float x)`, `TryGet`, `Remove`, `Seed`.

### Foreuse (`Scripts/TunnelDigger/Digger/`)
- `Digger` (`RequireComponent(Rigidbody2D)`) : réfs `DiggerArm Arm`, `FuelTank Fuel`. `ControlsEnabled`. `ResetAt(Vector2)` (vitesse nulle, bras replié). `FixedUpdate` : A/D → `linearVelocity.x = input × MoveSpeed` ; Espace + au sol (`OverlapBox` sous les roues) → hop. `Init()`.
- `DiggerArm` :
  - réfs `_shoulder, _upperArm, _forearm, _wheel, _wheelVisual` ; `_upperLength, _forearmLength` (longueurs de base) ; `_blockMask` ; `_biteSlowdown = 0.35`, `_minReach = 0.5`, `_wheelSpinSpeed`, `_camera`.
  - `Update` : cible = souris clampée dans [min, `ArmReach`] autour de l'épaule (si contrôles actifs).
  - `FixedUpdate` : la roue avance vers la cible à `ArmSpeed × (IsGrinding ? _biteSlowdown : 1)` ; `OverlapCircle(WheelRadius)` → `Hit` → `IsGrinding`.
  - `LateUpdate` : IK à 2 os (loi des cosinus, coude vers le haut). Les segments sont mis à l'échelle selon `ArmReach / (upper + forearm)`. Rotation visuelle de la roue, avec un léger tremblement quand elle meule.
  - `Fold()` : la roue revient en position repliée.
- `FuelTank` : `Capacity`, `Current`, `Refill()`, `Drain(float dt, bool grinding)`, events `Changed`, `Emptied`.

### Séquence de run (`Scripts/TunnelDigger/Sequence/`)
- `PrepareRunHandler` : `Tunnel.Generate()`, `Digger.ResetAt(DiggerStartPosition)`, `Fuel.Refill()`, `Digger.ControlsEnabled = false`.
- `FadeHandler(bool toBlack)` : `MenuManager.Get<FadeMenu>()` → fondu (PrimeTween, temps réel), puis `Continue()`.
- `HomeHandler` : `Show<UpgradeMenu>`, attend `GoRequested`, `Hide`.
- `RunHandler` : `Show<DiggerHudMenu>`, contrôles actifs, attend `Fuel.Emptied`, contrôles coupés, `Hide` du HUD.

### Menus (`Menus/`, namespace `Menus`, créés via `CreateMenuWindow` par toi, puis complétés par moi)
- `FadeMenu` : `CanvasGroup` plein écran noir. `Tween FadeTo(float alpha, float duration)`. Reste affiché (bloque les raycasts seulement quand l'alpha est supérieur à 0).
- `UpgradeMenu` : liste d'`UpgradeEntry` (nom, niveau, coût, bouton Acheter, grisé si pas assez d'or ou niveau max), bouton Go, event `GoRequested`. Se reconstruit sur `UpgradeState.Changed` et `Account.Updated`.
- `UpgradeEntry` (composant d'un prefab d'entrée) : TMP textes + `Button`, `Setup(UpgradeSettings)`, `Refresh()`.
- `DiggerHudMenu` : barre de carburant (`Image.fillAmount`), distance.

## Fichiers
Nouveaux (`Assets/_Game/Scripts/TunnelDigger/`) :
- `DiggerBoot.cs`, `DiggerSequenceProvider.cs`, `InitDiggerGameHandler.cs`, `DiggerGame.cs`, `DiggerLevel.cs`
- `Stats/DiggerStat.cs`, `Stats/DiggerSettings.cs`, `Stats/UpgradeSettings.cs`, `Stats/UpgradeState.cs`, `Stats/DiggerStats.cs`
- `Tunnel/TunnelElement.cs`, `Tunnel/BlockSettings.cs`, `Tunnel/BlockWeight.cs`, `Tunnel/TunnelLayer.cs`, `Tunnel/TunnelSettings.cs`, `Tunnel/Block.cs`, `Tunnel/Tunnel.cs`
- `Digger/Digger.cs`, `Digger/DiggerArm.cs`, `Digger/FuelTank.cs`
- `Sequence/PrepareRunHandler.cs`, `Sequence/FadeHandler.cs`, `Sequence/HomeHandler.cs`, `Sequence/RunHandler.cs`

Complétés après scaffolding : `Menus/FadeMenu/FadeMenu.cs`, `Menus/UpgradeMenu/UpgradeMenu.cs` (+ `UpgradeEntry.cs`), `Menus/DiggerHudMenu/DiggerHudMenu.cs`.

Hors code : `brainstorm/idees.md` (Session 24).

Modifiés : aucun script existant.

## Steps
- [x] 0. Noter la Session 24 dans `brainstorm/idees.md` : profil d'envies, concept Tunnel Digger, audits (Core Loop, Red Team, Lotus), références (Bucket Crusher, Motherload, Rock Bottom, Keep on Mining!, Kingdom…), question de proto.
- [x] 1. Git : commit du WIP `spin-hero`, puis `git switch -c tunnel-digger`.
- [x] 2. Boot : `DiggerGame`, `DiggerLevel`, `DiggerBoot`, `DiggerSequenceProvider` (boot), `InitDiggerGameHandler`.
- [x] 3. Stats : `DiggerStat`, `DiggerSettings`, `UpgradeSettings`, `UpgradeState`, `DiggerStats`.
- [x] 4. Tunnel : `TunnelElement`, `BlockSettings`, `BlockWeight`, `TunnelLayer`, `TunnelSettings`, `Block`, `Tunnel`.
- [x] 5. Foreuse : `FuelTank`, `Digger` (déplacement + hop), `DiggerArm` (cible souris, IK, meulage, dégâts).
- [ ] 6. (Toi) Créer `FadeMenu`, `UpgradeMenu`, `DiggerHudMenu` via `CreateMenuWindow`.
- [ ] 7. Menus : code de `FadeMenu`, `UpgradeMenu` + `UpgradeEntry`, `DiggerHudMenu`.
- [ ] 8. Boucle de run : `PrepareRunHandler`, `FadeHandler`, `HomeHandler`, `RunHandler`, `RunSequence`, `StartRunLoop`.
- [x] 9. Recompile, 0 erreur.

## Manips éditeur (toi, après code)
1. `Boot.unity` : ajouter `DiggerBoot` (mêmes refs que `SpinHeroBoot`, index 3), désactiver `SpinHeroBoot`.
2. Créer `Scenes/TunnelDigger.unity`, l'ajouter aux Build Settings (index 3). Y placer :
   - `DiggerLevel` (refs `Settings`, `Upgrades`, `Tunnel`, `Digger`, `DiggerStartPosition`) ;
   - `Tunnel` (transform = coin bas-gauche) ;
   - `DiggerStartPosition` (point de départ de la foreuse, sur la zone maison) et les sprites de la maison ;
   - Cinemachine Camera qui suit `Digger` ;
   - EventSystem.
3. Layer `DiggerBlocks` : le prefab `Block` dessus, et `_blockMask` du bras réglé dessus.
4. Prefab `Block` (`Prefabs/TunnelDigger/`) : `SpriteRenderer` (Square), `BoxCollider2D` (size 1), `Block`, `PooledObject` (PoolSize ~1500).
5. `Digger` dans la scène :
   - `Rigidbody2D` : Dynamic, gravité 1, freezeRotation, Interpolate ;
   - `BoxCollider2D` ou `CapsuleCollider2D` avec un `PhysicsMaterial2D` friction 0 ;
   - `Digger` + `FuelTank` ;
   - enfant `Arm` : `DiggerArm`, `Shoulder` → `UpperArm` (sprite, pivot à la base) → `Forearm` (sprite, pivot à la base), plus `Wheel` (hors hiérarchie des os, sprite rond + enfant visuel).
6. SOs (`ScriptableObjects/TunnelDigger/`) :
   - `DiggerSettings` ;
   - `TunnelSettings` : Bedrock indestructible gris ; couche 0 = Terre (résistance 1) et Pierre (3) ; couche 60 = Pierre et Roche (6) ; minerais Or (2, Gold 3) et Gemme (5, Gold 10) avec un faible poids ;
   - 4–5 `UpgradeSettings` : WheelDamage, ArmReach, FuelCapacity, ArmSpeed, MoveSpeed.
7. Prefab `UpgradeEntry` (TMP nom, niveau, coût + `Button`), assigné dans `UpgradeMenu`. `FadeMenu` : `Image` noire plein écran + `CanvasGroup`. `DiggerHudMenu` : `Image` (Filled) + 2 TMP.

## Gobelin à pied (step 10)
- Décisions : déplacement horizontal simple (`Rigidbody2D`, gravité, pas de saut). Le gobelin reste dans la zone maison, bornée par `_leftLimit` / `_rightLimit`. **E** près de la foreuse (`_enterRange`, en X) → il est caché, la caméra suit la foreuse, la run démarre. Pas de sortie pour l'instant.
- `Player/Player.cs` : `Init` (ignore les collisions avec la foreuse), `SetControlsEnabled`, `ResetAt`, `Hide`, `CanEnterDigger`, `Vehicle`. Sur `Interact` près de la foreuse : `Vehicle = digger`, `Hide()`, `digger.Enter(this)`.
- `Digger.Enter(Player)` : `Driver = player`, `TurnOn()`, `CameraManager.FocusDigger()`. Pas de handler dédié : `RunSequence` = `PrepareRun` → `Run` (active le player, attend la panne sèche) → `Wait`.
- `DiggerLevel` : `Player`, `PlayerSpawn`, `CameraManager`.
- `Cameras/CameraManager.cs` : deux `CinemachineCamera` (player, digger), `Follow` assignés dans `Init`. `FocusPlayer()` / `FocusDigger()` (priorités), `Snap()`.
- [x] 10. Gobelin à pied et entrée dans la foreuse. Compile OK.

## Intentions futures (hors proto actuel)
Voir Session 25 dans `brainstorm/idees.md`. À faire après validation du bras :
- Gobelin à pied dans la zone maison. La run commence en entrant dans la foreuse.
- Les blocs détruits laissent des résidus, que le gobelin aspire avec un aspirateur visé à la souris.
- Les résidus sont la **seule source d'or**. Ceux qui ne sont pas aspirés au coucher sont **perdus**.
- Se coucher remet les stats à zéro. Le tunnel est **régénéré** chaque jour.
- Ouvert : batterie du jour partagée foreuse et aspirateur, aspirateur physique ou abstrait.

## Vérification
- Play depuis Boot : la scène se charge, un fondu révèle la maison et le menu d'améliorations (or visible). Go → le menu se ferme, les contrôles sont actifs, le HUD est visible.
- A/D déplace le châssis, qui tombe dans les trous. Espace permet de remonter une marche.
- La roue suit la souris dans la limite de portée et ralentit visiblement en meulant. Les blocs encaissent (punch) puis disparaissent. Le minerai ajoute de l'or. Le bedrock est indestructible.
- Le carburant baisse, plus vite en meulant. À 0 : fondu au noir, retour à la maison, tunnel régénéré (nouvelle seed loggée), menu d'améliorations.
- Acheter une amélioration dépense l'or et augmente la stat (portée visiblement plus longue, dégâts, carburant). Le bouton est grisé si l'or manque ou au niveau max.
- Distance affichée.
- **Test design** : 10 min en formes grises. Est-ce que le geste du bras est jouissif ? Est-ce qu'on relance par envie ?
- Réactiver `SpinHeroBoot` ou `Boot` → les autres protos fonctionnent toujours.
