# Spin Hero — Proto (bases)

## Contexte
Nouveau proto issu de `brainstorm/idees.md` (session 22) : une toupie (spinner) vue du dessus, lancée depuis le centre d'une carte en grille, qui ricoche sur des blocs. Branche dédiée `spin-hero`. On reproduit le schéma Boot → scène de jeu → Level, dans un namespace séparé de l'existant (`SpinHero`).

Périmètre : la carte (grille de blocs poolés, avec coordonnées) et le spinner lancé en slingshot (LineRenderer). Hors périmètre : brouillard, ennemis, magasins, horloge du boss, caméra qui suit.

## Décisions
- **Branche** : commit du WIP actuel sur `pinball`, puis `git switch -c spin-hero`.
- **Boot** : même scène `Boot.unity`. Nouveau composant `SpinHeroBoot` à côté de `Core.Boot`. On désactive `Boot` et on active `SpinHeroBoot` (bascule en un clic, ancien jeu intact).
- **Scène** `Scenes/SpinHero.unity`, build index 2. `Game.unity` reste en index 1.
- **Namespace** `SpinHero`, dossier `Scripts/SpinHero/`. Accès global : `SpinGame` (statique) et `SpinLevel` (MonoBehaviour), pas de collision avec `Core.Game` / `Core.Level`.
- **Systèmes globaux réutilisés** via `Core.Game` : `Input` et `Economy`. On ne les duplique pas.
- **Pas de `CombatClock`** dans ce proto. La scène SpinHero n'en contient pas, donc `Physics2D.simulationMode` reste en `FixedUpdate` (réglage projet). Le gameplay utilise `FixedUpdate` / `Update` Unity standards. L'input se lit dans `Update` (temps réel).
- Gravité projet `(0, -9.81)` : spinner `gravityScale = 0`. Blocs sans `Rigidbody2D` (colliders statiques).
- **Carte** = grille 2D (x, y). Tout élément est un `MapElement` avec `Vector2Int Coordinates`. `Map` convertit cellule ↔ monde (`CellSize`, origine = coin bas-gauche) et indexe les éléments par coordonnées.
- **Génération** : aléatoire simple avec seed. Grille `Width × Height`, bordure de murs indestructibles, chaque case intérieure a `FillChance` de recevoir un bloc (type pondéré), zone centrale vide de rayon `EmptyRadius`. `Seed = 0` → seed aléatoire, loggée.
- **Blocs** : un seul prefab `Block` (`SpriteRenderer` carré + `BoxCollider2D`), poolé. Le type vient d'un SO `BlockSettings` (couleur, résistance, or). 4 types : **Mur** (indestructible), **Simple**, **Or**, **Dur** (résistance élevée).
- **Dégâts** : chaque choc fait `Resistance -= Damage`. À 0, le bloc est retiré de la `Map`, relâché dans le pool, et donne son or à `Game.Economy.PlayerAccount` (`CurrencyType.Gold`, affiché par `ResourcesMenu`).
- **Rebond** : tout choc compte comme un rebond, que le bloc soit détruit ou non. Le spinner rebondit toujours (pas de traversée).
- **Spinner** :
  - `Damage` : dégâts infligés par choc.
  - `BounceCount` : rebonds par lancer. À 0, arrêt forcé.
  - `Speed` : vitesse **fixe** (révision : `LaunchSpeed` et décélération supprimées). `linearVelocity = direction × Speed` à chaque `FixedUpdate`.
  - Rebond : `Vector2.Reflect(direction, normale du contact)` dans `OnCollisionEnter2D` (normale orientée vers le spinner ; ignoré si le spinner s'éloigne déjà de la surface, pour éviter le double rebond dans les coins).
- **Slingshot** : quand le spinner est arrêté, on appuie (clic gauche, `Game.Input.Player.Select`), on tire en arrière et on relâche. La direction de lancement est l'opposé du tir. Le `LineRenderer` montre la direction de lancement, de longueur proportionnelle au tir (clampée). Sous `_minPull`, rien n'est lancé. Clic droit (`RSelect`) annule. La longueur du tir ne change pas la vitesse pour l'instant (lancer = toujours `LaunchSpeed`).
- **Caméra** : fixe, cadre toute la carte (réglage manuel dans la scène).

## Existant réutilisé
- `Scripts/Sequence/Sequence.cs`, `Handler.cs`, et les handlers `InitInputHandler`, `InitEconomyHandler`, `InitMenusHandler`, `LoadSceneHandler`, `SetActiveSceneHandler`, plus `LoadLevelContext` (`SequenceProvider.cs`).
- `Scripts/Pooling/Pooler.cs` (`SetPool`, `Get(prefab, pos, rot)`, `Release`), `IPoolable`, `ComponentPoolExtensions`.
- `Core.Game.Input.Player.Select` / `RSelect` + `Mouse.current.position` + `Camera.ScreenToWorldPoint` (pattern de `Skills/SkillCaster.cs`).
- `Core.Game.Economy.PlayerAccount.Add(CurrencyType.Gold, amount)` (`Economy/Account.cs`).
- `Menus.ResourcesMenu` (affichage de l'or), `MenuManager.Show<T>()`.

## Approche

### Boot et séquence (`Scripts/SpinHero/`)
- `SpinHeroBoot : MonoBehaviour` (namespace `SpinHero`). Champs : `_menuDatabase`, `_menuRoot`, `_gameSceneBuildIndex = 2`, `_economy`. `Start` → `SpinSequenceProvider.BootSequence(...).Start()`.
- `SpinSequenceProvider` (statique) : `BootSequence` = `InitInputHandler` → `InitEconomyHandler` → `InitMenusHandler` → `LoadSceneHandler(index)` → `SetActiveSceneHandler` → `InitSpinGameHandler`.
- `InitSpinGameHandler : Handler` : `SpinGame.Init()`, `MenuManager.Show<ResourcesMenu>()`, `Continue()` si initialisé.

### Accès global
- `SpinGame` (statique) : `SpinLevel Level`, `bool IsInitialized`, `Init()` (`FindAnyObjectByType<SpinLevel>()` puis `Level.Init()`), `ResetStatics()` (`[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`).
- `SpinLevel : MonoBehaviour` : `[field: SerializeField] public Map Map`, `Spinner Spinner`, `SpinnerLauncher Launcher`. `Init()` dans l'ordre : `Map.Init()` → `Spinner.Init()` (placé sur `Map.CenterWorld`) → `Launcher.Init()`.

### Carte (`Scripts/SpinHero/Map/`)
- `MapSettings` (SO, `SpinHero/Map Settings`) : `public int Width = 30; public int Height = 30; public float CellSize = 1f; public int Seed; public float FillChance = 0.25f; public float EmptyRadius = 3f; public Block BlockPrefab; public BlockSettings WallBlock; public List<BlockWeight> Blocks;`
- `BlockWeight` (`[Serializable]`) : `public BlockSettings Block; public float Weight = 1f;`
- `BlockSettings` (SO, `SpinHero/Block`) : `public string Name; public Color Color = Color.white; public bool Indestructible; public int Resistance = 1; public int Gold;`
- `MapElement : MonoBehaviour` (abstract) : `public Vector2Int Coordinates { get; private set; }`, `public void SetCoordinates(Vector2Int)`.
- `Block : MapElement, IPoolable` :
  - `[SerializeField] private SpriteRenderer _renderer;`
  - `Settings`, `Resistance` (courante), `Setup(BlockSettings)` (couleur, résistance).
  - `Hit(int damage)` : ignoré si `Indestructible`. Sinon `Resistance -= damage`, petit punch PrimeTween, puis à 0 : or (`Game.Economy`), `SpinGame.Level.Map.Remove(this)`, `this.Release()`.
  - `OnGet` / `OnRelease` : reset du scale et des tweens.
- `Map : MonoBehaviour` :
  - `[SerializeField] private MapSettings _settings;`
  - `Dictionary<Vector2Int, MapElement> _elements`.
  - `Init()` : `Pooler.SetPool(BlockPrefab, estimation)`, puis `Generate()`.
  - `Generate()` : `System.Random(seed)`, bordure (`WallBlock`), intérieur (chance + poids, hors zone centrale), `Place(settings, coords)`.
  - `CellToWorld(Vector2Int)`, `WorldToCell(Vector2)`, `CenterCell`, `CenterWorld`.
  - `TryGet(Vector2Int, out MapElement)`, `Add(MapElement, Vector2Int)`, `Remove(MapElement)`, `Clear()` (relâche tous les blocs).
  - L'origine est la position du transform `Map`, les cellules sont centrées.

### Spinner (`Scripts/SpinHero/Spinner/`)
- `Spinner : MonoBehaviour` (`RequireComponent(Rigidbody2D)`) :
  - `[field: SerializeField] public int Damage { get; private set; } = 1;`
  - `[field: SerializeField] public int BounceCount { get; private set; } = 10;`
  - `[field: SerializeField] public float Speed { get; private set; } = 6f;`
  - `[field: SerializeField] public float LaunchSpeed { get; private set; } = 15f;`
  - `[SerializeField] private float _deceleration = 4f; [SerializeField] private Transform _visual; [SerializeField] private float _visualSpinSpeed = 720f;`
  - `IsMoving`, `RemainingBounces`, events `Launched`, `Bounced`, `Stopped`.
  - `Init()` : position = `Map.CenterWorld`, `Stop()`.
  - `Launch(Vector2 direction)` : ignoré si `IsMoving`. Vitesse = `LaunchSpeed`, `RemainingBounces = BounceCount`.
  - `FixedUpdate` : si `IsMoving`, vitesse cible = `Max(Speed, vitesse - _deceleration * dt)`, `linearVelocity = direction * cible`.
  - `OnCollisionEnter2D` : `Block` → `Hit(Damage)`. `RemainingBounces--`, `Bounced`. À 0 → `Stop()`.
  - `Update` : rotation du `_visual` (juice, proportionnelle à la vitesse).
- `SpinnerLauncher : MonoBehaviour` :
  - `[SerializeField] private LineRenderer _line; [SerializeField] private Camera _camera; [SerializeField] private float _maxPull = 3f; [SerializeField] private float _minPull = 0.3f;`
  - `Init()` : abonnement à `Select.started` / `canceled` et `RSelect.performed`. Désabonnement dans `OnDestroy`.
  - Appui (spinner arrêté, pointeur hors UI) → `_isAiming`. `Update` : tir = `spinner - souris`, clampé à `_maxPull`, line de `spinner` à `spinner + tir`.
  - Relâche : si tir ≥ `_minPull` → `Spinner.Launch(tir.normalized)`. Line masquée.

## Fichiers
Nouveaux (`Assets/_Game/Scripts/SpinHero/`) :
- `SpinHeroBoot.cs`, `SpinSequenceProvider.cs`, `InitSpinGameHandler.cs`, `SpinGame.cs`, `SpinLevel.cs`
- `Map/MapSettings.cs`, `Map/BlockWeight.cs`, `Map/BlockSettings.cs`, `Map/MapElement.cs`, `Map/Block.cs`, `Map/Map.cs`
- `Spinner/Spinner.cs`, `Spinner/SpinnerLauncher.cs`

Modifiés : aucun script existant.

Assets (toi, dans l'éditeur) : scène `Scenes/SpinHero.unity`, prefabs `Prefabs/SpinHero/Block.prefab` et `Spinner`, SOs `ScriptableObjects/SpinHero/` (MapSettings, 4 BlockSettings), `PhysicsMaterial2D` (bounciness 1, friction 0), Build Settings.

## Steps
- [x] 0. Git : commit du WIP sur `pinball` (« WIP pinball »), puis `git switch -c spin-hero`.
- [x] 1. `SpinGame`, `SpinLevel` (vide sauf refs), `InitSpinGameHandler`, `SpinSequenceProvider`, `SpinHeroBoot`.
- [x] 2. `MapElement`, `BlockSettings`, `BlockWeight`, `MapSettings`, `Block`.
- [x] 3. `Map` : coordonnées, index, génération seedée, pool.
- [x] 4. `Spinner` : lancer, vitesse entretenue, rebonds, dégâts aux blocs.
- [x] 5. `SpinnerLauncher` : slingshot + LineRenderer.
- [x] 6. Recompile (`unity cmd script recompile`), 0 erreur.

## Manips éditeur (toi, après code)
1. Boot.unity : ajouter `SpinHeroBoot` sur le même GameObject que `Boot` (mêmes refs menus/économie, index 2), désactiver `Boot`.
2. Créer `Scenes/SpinHero.unity` : `SpinLevel` (refs `Map`, `Spinner`, `Launcher`), `Map` (transform = coin bas-gauche, ex. `(-15, -15)`), caméra ortho qui cadre la carte (size ~16), EventSystem si besoin. Ajouter en Build Settings (index 2).
3. Prefab `Block` : `SpriteRenderer` (sprite Square), `BoxCollider2D` (size = 1), `Block` (ref renderer), `PooledObject` (PoolSize ~400).
4. Prefab/objet `Spinner` dans la scène : `Rigidbody2D` (Dynamic, gravityScale 0, Continuous, Interpolate, freezeRotation), `CircleCollider2D` + `PhysicsMaterial2D` (bounciness 1, friction 0), enfant `Visual` (sprite), `Spinner`. Objet `Launcher` : `LineRenderer` (2 points, largeur ~0.1), `SpinnerLauncher` (refs line, caméra).
5. SOs : `MapSettings` (BlockPrefab, WallBlock) + 4 `BlockSettings` (Mur indestructible gris, Simple résistance 1 blanc, Or résistance 2 jaune + Gold 5, Dur résistance 5 brun), poids dans `Blocks` (Simple 6, Or 1, Dur 2).

## Vérification
- Play depuis Boot : la scène SpinHero se charge, la carte apparaît (bordure de murs, blocs colorés, centre vide), le spinner est au centre. L'or s'affiche dans `ResourcesMenu`.
- Même `Seed` non nulle → même carte. `Seed = 0` → carte différente à chaque Play (seed loggée).
- Clic + tir en arrière : la ligne montre la direction de lancement. Relâche → le spinner part, ralentit jusqu'à `Speed`, rebondit sans perdre de vitesse.
- Chaque choc : bloc `Resistance -= Damage`, punch. Bloc détruit = disparaît (retour au pool). Bloc d'or détruit = or ajouté. Mur jamais détruit.
- Après `BounceCount` rebonds, le spinner s'arrête. On peut relancer. Pas de lancement possible pendant le mouvement.
- Clic droit pendant la visée → annule. Petit tir (< `_minPull`) → rien.
- Désactiver `SpinHeroBoot`, réactiver `Boot` → l'ancien jeu fonctionne comme avant.
