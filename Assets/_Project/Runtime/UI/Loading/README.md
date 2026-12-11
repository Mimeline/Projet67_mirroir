# Loading

`Spinner` : la roue de chargement unique du projet. Elle fait tourner l'image de l'objet où elle est posée, tant que cet objet est actif.

`ActionRun.Run(call, button, loading, error)` : la séquence commune « bloquer le bouton, montrer la roue, appeler, afficher l'erreur ». L'appelant passe l'appel déjà suivi par `EventGate.Watch` ; elle rend l'`ApiException` (null si le serveur a accepté). `button`, `loading` et `error` peuvent être absents ou détruits pendant l'appel : rien n'est touché alors. Utilisée par `StockNext`, `RepairActions`, `SaleAccept`, `PriceChoice` et `MessageDetail` ; définie une fois (règle de Selixy : jamais de copie, toujours référencer). `BoxScreen` garde son propre déroulé : son appel ne rend pas une `ApiException` simple.

## Usage

- Poser `Spinner` sur un objet qui porte une `Image`, laisser l'objet inactif.
- Dans le composant qui attend, un champ `[SerializeField] Spinner loading;`, puis `loading.Show()` avant l'attente et `loading.Hide()` à la réponse.
- Sans code : activer ou désactiver l'objet suffit, la rotation tourne tant qu'il est actif.
- Elle tourne en temps non écoulé (`unscaledDeltaTime`) ; la vitesse se règle dans `degreesPerSecond` (360 par défaut).

## Image

- L'image posée aujourd'hui est `Content/Sprites/Icons/SkipNext.png`, la seule icône du projet ; une icône de roue dédiée reste à fournir.
