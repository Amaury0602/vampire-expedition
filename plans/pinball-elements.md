# Pinball Elements & Effects

## Contexte
La table de pinball existe (`PinballTable`, `Bumper`, `Pin`, `BuyBallButton`, bille poolée), mais rien ne relie la table aux unités.
Objectif : éprouver une architecture générique « élément de table → effets », avec un seul cas concret : un bumper qui fait spawn une unité.

## Décisions
- Tout élément de la table dérive de `PinballBaseElement` (abstract MonoBehaviour). `BuyBallButton` est externe à la table : inchangé.
- Un élément porte une liste d'effets et un nombre de coups requis. Un élément sans effet est valide (`Pin`).
- Pas de référence à la table sur l'élément : accès via `Game.Level.Pinball`.
- **Effets = ScriptableObject** (`PinballEffect`, abstract). Pas de `SerializeReference`. Effets sans état (asset partagé entre éléments). Données en champs publics (convention SO).
- Contexte passé aux effets : struct `PinballHit` (`Element`, `Ball`, `Position`), extensible sans changer la signature.
- **X déclenchements = 1 application** : `TriggersRequired` (défaut 1) sur chaque `PinballEffect`. « Déclenchement » reste générique (aujourd'hui un coup de bille, plus tard d'autres conditions). L'effet SO étant partagé, le compteur vit sur l'élément (un par effet). Compteur remis à 0 à l'application et à chaque ouverture de la table (nouvelle manche). Conservé entre les billes d'une même manche. Event de progression exposé, pas de visuel (anneau) pour l'instant. Pas de cooldown.
- Seul déclencheur : collision d'une bille (`Rigidbody2D` dynamique) avec un `Bumper`.
- Seul effet : `SpawnUnitEffect`. L'unité apparaît directement à son slot dans `PlayerZone` (pas de tween pour l'instant).
- `PinballTable.Init()` collecte les éléments enfants. `PinballTable.Open()` remet leurs compteurs à 0.

## Hors périmètre (exemples, ne pas coder)
- Gates / triggers traversants, `GainGoldEffect`, visuel de progression (anneau), PV et vitesse max de la bille, plafond `MaxUnits`, tween bumper → slot, progression persistante.

## Approche

### `Scripts/Pinball/` (namespace `Pinball`)
- `PinballHit` (struct) : `PinballBaseElement Element`, `Rigidbody2D Ball`, `Vector2 Position`.
- `PinballEffect` : `abstract class PinballEffect : ScriptableObject`, `public int TriggersRequired = 1;`, `public abstract void Apply(PinballHit hit);`
- `SpawnUnitEffect : PinballEffect` (`[CreateAssetMenu(menuName = "Pinball/Effects/Spawn Unit")]`) : `public UnitSettings Unit;` → `Game.Level.Deployment.SpawnPlayer(Unit.Prefab)`.
- `Units/UnitSettings` (SO, `Units/Unit`) : `public string Name; public Sprite Icon; public UnitController Prefab;` (icône affichée plus tard sur le bumper).
- `PinballBaseElement` (abstract MonoBehaviour) :
  - `[SerializeField] private List<PinballEffect> _effects;`
  - `private int[] _triggerCounts` (un compteur par effet, même index que `_effects`).
  - `public IReadOnlyList<PinballEffect> Effects`, `public int GetTriggerCount(int effectIndex)`.
  - `public void ResetTriggers()` : compteurs à 0, event `TriggersChanged`.
  - `protected void Trigger(Rigidbody2D ball, Vector2 position)` : incrémente le compteur de chaque effet ; ceux qui atteignent `TriggersRequired` (≥ 1) sont remis à 0 puis appliqués, event `EffectApplied`. Event `TriggersChanged`.
  - `public event Action<PinballBaseElement> TriggersChanged`, `public event Action<PinballEffect, PinballHit> EffectApplied`.
- `Bumper : PinballBaseElement` : `OnCollisionEnter2D` → ignore si `!Game.Level.Pinball.IsActive` ou si `collision.rigidbody` n'est pas dynamique → punch visuel + `Trigger(collision.rigidbody, contact point)`.
- `Pin : PinballBaseElement` : aucun effet, logique inchangée (garde `Game.Level.Pinball.IsActive`).
- `PinballTable` : `private PinballBaseElement[] _elements`, rempli dans `Init()` via `GetComponentsInChildren<PinballBaseElement>(true)`. `Open()` → `ResetTriggers()` sur chaque élément.

### `Battle/Deployment`
- `SpawnPlayer(UnitController prefab)` : slot = `GetSlot(PlayerZone, Battlefield.PlayerUnits.Count)`, `Pooler.Get`, `ResetAt`, `Battlefield.Add(unit, Team.Player)`, ajout à `_players` (pour `ClearDeadPlayers`).

## Fichiers
Nouveaux :
- `Scripts/Pinball/PinballBaseElement.cs`, `PinballEffect.cs`, `PinballHit.cs`, `SpawnUnitEffect.cs`

Modifiés :
- `Scripts/Pinball/Bumper.cs`, `Pin.cs`, `PinballTable.cs`
- `Scripts/Battle/Deployment.cs`

## Steps
- [x] 1. `PinballHit`, `PinballEffect`, `PinballBaseElement`.
- [x] 2. `PinballTable` : collecte des éléments dans `Init()`, `ResetTriggers()` dans `Open()`.
- [x] 3. `Bumper`, `Pin` dérivent de `PinballBaseElement`.
- [x] 4. `Deployment.SpawnPlayer`.
- [x] 5. `SpawnUnitEffect`.
- [x] 6. Recompile, 0 erreur.

## Manips éditeur (toi, après code)
1. Créer un asset `Units/Unit` (ex. `Archer` : Name, Icon, Prefab `ArcherUnit`), puis un asset `Pinball/Effects/Spawn Unit` (ex. `SpawnArcher`) qui le référence.
2. Sur le(s) bumper(s) de la table : ajouter l'asset dans `Effects`. Régler `TriggersRequired` sur l'asset d'effet.
3. Vérifier que `PlayerZone` est assez grande.

## Vérification
- Play depuis Boot : acheter une bille. Avec `TriggersRequired = 3` sur l'effet, une unité apparaît dans `PlayerZone` tous les 3 coups sur le bumper ; le compteur continue d'une bille à l'autre, et repart de 0 à la room suivante.
- Les flippers et le contact flipper/bumper ne spawnent rien.
- Fight : les unités spawnées combattent, les mortes sont nettoyées en fin de room (`ClearDeadPlayers`).
- Bumper sans effet : punch visuel seul, aucune erreur.
