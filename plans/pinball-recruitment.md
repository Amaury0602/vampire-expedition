# Pinball Recruitment (layer parallèle)

## Contexte
Le concept manque d'un hook « GIF 3 s » (critère sessions 7/9 de `brainstorm/idees.md`). Le narratif (échos, chronique) fidélise mais ne se montre pas en GIF.
Piste : phase de recrutement pinball avant chaque combat, inspirée de Cup Heroes (Voodoo, mobile validé, port Xbox jugé « grindy »), selon la méthode Ball x Pit (session 9).

Boucle par room : voir les ennemis → acheter des billes avec l'or du run → chaque bump sur un bumper fait spawn une unité → bouton Fight → autobattle existant → l'or des kills sert à acheter les billes de la room suivante.

Plan **expérimental et parallèle** : layer ajouté par-dessus l'existant, sans rien casser. Désactivable : si `Level.Pinball` est null, la séquence actuelle reste inchangée.

## Décisions (proto, à valider)
- **Phase séparée avant le combat** (style Cup Heroes), pas dans l'arène.
- **Héros nommés** = roster de départ (`PlayerRosterSettings`, `Hero`, sorts), inchangés. **Bumpers = piétaille anonyme** (prefabs `UnitController` sans `Hero`).
- 1 bump = 1 unité spawn. Plafond `MaxUnits` pour la lisibilité et la perf. Variante « X bumps = upgrade » plus tard si l'écran sature.
- Piétaille persistante entre les rooms, comme les unités actuelles : survivants gardés, morts perdus.
- **Or du run** : simple compteur dans `World` (`Gold`), non sauvegardé. `EconomyService` (méta) pas branché pour l'instant.
- Or gagné : `WorldSettings.GoldPerKill` par ennemi tué, plus `StartingGold`.
- **Physique en script, filtrée par layer** (Unity 6.3 : `Physics2D.Simulate(float deltaTime, int simulationLayers)`). Layer `Pinball` dans la scène Game. Pas de scène dédiée. Collision Matrix : `Pinball` ne collisionne qu'avec `Pinball`.
- **Rythme linéaire, sans retour** : le joueur voit les ennemis, joue au pinball autant qu'il veut (ou pas du tout), puis lance le combat. Le combat lancé, plus de pinball.
- `CombatClock` **inchangée** : elle reste stoppée pendant la préparation (existant, évite que l'IA attaque et que le mana se remplisse). Pendant la préparation, seul `PinballTable` simule, et seulement `PinballMask`. Pendant le combat, plus aucune bille et la table est statique : la simulation globale de `CombatClock` n'a pas besoin de filtre.
- Gravité projet déjà `(0, -9.81)` : billes `gravityScale = 1`, unités à `gravityScale = 0` (à vérifier sur les prefabs).
- **Temps** : la phase pinball n'est pas du combat. Elle tourne en temps réel (`Time.fixedDeltaTime`), `CombatClock` stoppée comme aujourd'hui en préparation.
- **Contrôle v1** : lanceur avec visée souris (clic = lancer une bille achetée). **Flippers en v2**, si la v1 ne donne pas assez de skill.
- **Rendu : sprites 2D dans le monde** (pas d'UI). L'UI se limite au HUD `RecruitMenu` (or, prix, Toggle, Fight).
- **Toggle on/off par pan caméra** : la table est posée dans le monde, à gauche du battlefield, hors cadre. Ouvrir = la caméra glisse vers la table (tween PrimeTween temps réel), une bande de `PlayerZone` reste visible au bord. Fermer ou Fight = retour sur le battlefield. Ouvrir/fermer à volonté pendant la préparation.
- L'unité spawn sur le bumper puis vole (tween) vers son slot dans `PlayerZone` : le lien bump → soldat reste dans le plan.

## Existant réutilisé (rien à jeter)
- Toute la boucle `World` / `BattleRoom` / `BattleRoomSequence` / `StartBattle` / `MoveToNextRoom`.
- `Deployment` : `Spawn` gère déjà une liste de prefabs → ajout d'un `SpawnPlayer(prefab, from)` unitaire.
- `Battlefield.Add/Remove/UnitRemoved` : sert aussi à détecter les kills pour l'or.
- `Pooler` pour les billes et les unités. `InitPoolsHandler` : ajouter la bille et les prefabs des bumpers.
- `SkillCaster` / `ManaPool` / `Hero` : inchangés (les héros gardent leurs sorts).
- Menus via `CreateMenuWindow` + `MenuDatabase`.

## Approche

### Data (`Scripts/Pinball/`, namespace `Pinball`)
- `PinballSettings` (SO) : `public PinballBall BallPrefab; public int BallPrice = 10; public int MaxUnits = 30; public float LaunchSpeed = 15f; public float MaxBallLifetime = 10f;`
- `WorldSettings` : `+ public int StartingGold = 30; public int GoldPerKill = 5;`

### Runtime
- `World` : `Gold`, `event Action<int> GoldChanged`, `AddGold(int)`, `TrySpendGold(int)`. Init à `StartingGold` dans `Start()`.
- `PinballTable` (MonoBehaviour, scène Game, référencé par `Level.Pinball`) : `[field: SerializeField] Transform Launcher`, `List<PinballBumper> Bumpers`, `Collider2D Drain`, `LayerMask PinballMask`. Dans `FixedUpdate`, quand `IsActive` : `Physics2D.Simulate(Time.fixedDeltaTime, PinballMask)`. `Open()` / `Close()`, `TryLaunch(Vector2 direction)` (dépense l'or, `Pooler.Get` bille), `event Action<PinballBumper> Bumped`, `ActiveBalls`.
- `PinballCamera` (ou méthodes sur `PinballTable`) : `[SerializeField] Transform _battleView, _tableView`, `ShowTable()` / `ShowBattle()` = tween de la position (et taille ortho) de la caméra.
- `PinballBumper` : `[field: SerializeField] public UnitController UnitPrefab`, juice du bump (scale punch PrimeTween, flash), `OnCollisionEnter2D` → notifie la table.
- `PinballBall` (`IPoolable`) : rebond (PhysicsMaterial2D), release au drain ou après `MaxBallLifetime`.
- `Level.Pinball` : propriété sérialisée (système du niveau). Null autorisé (layer désactivé). `PinballTable.Init()` appelé par `Level.Init()`.
- `Deployment.SpawnPlayer(UnitController prefab, Vector2 from)` : spawn au bumper, `Battlefield.Add(Team.Player)`, tween vers `GetSlot(PlayerZone, count)`.
- Or des kills : `GoldOnKill` (abonné dans `StartBattleHandler` ou un petit handler) sur `Battlefield.UnitRemoved`, si unité ennemie morte → `World.AddGold`.

### Séquences
- `BattleRoomSequence` : `PrepareBattle` → **`RecruitHandler`** → `StartBattle` → `MoveToNextRoom`.
  - `PrepareBattleHandler` : ne bloque plus sur Enter si `Game.Level.Pinball != null` (`Continue()` direct).
  - `RecruitHandler` : `Pinball.Open()`, show `RecruitMenu` (or, prix bille, bouton Toggle, bouton Fight). Toggle → `ShowTable()` / `ShowBattle()`. Clic sur la table (raycast monde, ignoré si pointeur sur UI) → `TryLaunch`. `Bumped` → `Deployment.SpawnPlayer` si `< MaxUnits`. `FightRequested` → attend `ActiveBalls == 0` (ou les release) → `ShowBattle()` → `Close()` → `Continue()`.

## Fichiers
Nouveaux :
- `Scripts/Pinball/PinballSettings.cs`, `PinballTable.cs`, `PinballBumper.cs`, `PinballBall.cs`
- `Scripts/Sequence/Handlers/RecruitHandler.cs`
- `Menus/RecruitMenu/RecruitMenu.cs` (via `CreateMenuWindow`)
- Layer `Pinball` (Tags & Layers)

Modifiés :
- `Scripts/Core/Level.cs` (`Pinball`, init)
- `Scripts/Worlds/World.cs`, `WorldSettings.cs` (or)
- `Scripts/Battle/Deployment.cs` (`SpawnPlayer`)
- `Scripts/Sequence/SequenceProvider.cs`, `Handlers/PrepareBattleHandler.cs`, `StartBattleHandler.cs` (or des kills), `InitPoolsHandler.cs`
- `Scripts/Boot.cs` ou `Level` (`PinballSettings`)

## Steps
- [ ] 0. (Toi) Créer `RecruitMenu` via `CreateMenuWindow` (texte or, texte prix, bouton Fight). Créer le layer `Pinball` et régler la Collision Matrix (Pinball ↔ Pinball uniquement).
- [ ] 1. Or du run : `World.Gold` + `WorldSettings.StartingGold/GoldPerKill` + gain sur kill. Log console.
- [ ] 2. `Level.Pinball` + `PinballTable.Init()`.
- [ ] 3. `PinballBall`, `PinballBumper`, `PinballTable` (simulation locale, lancer visé, drain).
- [ ] 4. `Deployment.SpawnPlayer` + tween bumper → slot.
- [ ] 5. `RecruitHandler` + `RecruitMenu` + branchement `BattleRoomSequence`, `PrepareBattle` non bloquant.
- [ ] 6. `InitPoolsHandler` : bille + prefabs des bumpers.
- [ ] 7. Juice minimal : punch du bumper, pop de l'unité, son, compteur d'or animé.
- [ ] 8. Recompile, 0 erreur.
- [ ] 9. (v2, si besoin) Flippers.

## Manips éditeur (toi, après code)
1. Prefab `PinballTable` (instancié dans la scène Game, assigné sur `Level`), tout sur le layer `Pinball` : `PinballTable` + murs (`EdgeCollider2D`), 3 bumpers (`CircleCollider2D` + `PinballBumper` : tank, épée, arc), lanceur, drain (trigger). Placer la table à gauche du battlefield, hors cadre. Deux transforms vides `BattleView` / `TableView` pour les positions caméra.
2. Prefab `PinballBall` (`Rigidbody2D`, `CircleCollider2D`, `PhysicsMaterial2D` bounciness ~0.8).
3. 3 prefabs de piétaille (variantes `UnitController` sans `Hero`).
4. Asset `PinballSettings`, assigné sur `Boot`. `WorldSettings` : `StartingGold`, `GoldPerKill`.
5. `Deployment.PlayerZone` assez grande pour `MaxUnits`.

## Vérification
- Play depuis Boot : la room 1 montre les ennemis et la table. Acheter une bille enlève de l'or. Chaque bump fait spawn une unité qui rejoint la zone joueur.
- Fight → combat inchangé, héros et sorts OK. Chaque kill ajoute de l'or. La room suivante permet de racheter des billes.
- Sans `Level.Pinball` : comportement actuel (Enter pour combattre).
- Fight possible sans lancer une seule bille. Pendant le recrutement, les unités ne bougent pas et leurs sensors ne réagissent pas.
- **Test design** (le vrai) : formes grises, 10 min de jeu. Est-ce que tu relances la bille par envie ? Un GIF de 3 s se comprend-il sans texte ? Sinon : flippers (step 9), ou abandon du layer.
