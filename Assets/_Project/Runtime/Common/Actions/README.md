# Actions

`ActionRun.Run(call, button, loading, error)` : la séquence commune « bloquer le bouton, montrer la roue, appeler, afficher l'erreur ». L'appel est suivi par `EventGate` ; elle rend l'`ApiException` (null si le serveur a accepté). `button` et `loading` peuvent être absents. Si l'écran est détruit pendant l'appel, rien n'est touché après.

## Pourquoi

- La séquence était copiée dans `SalesCalls`, `RepairActions` et `StockNext` ; elle est définie une fois (règle de Selixy : jamais de copie, toujours référencer).
- `BoxScreen` et `MessageDetail` gardent leur propre déroulé : leur appel ne rend pas une `ApiException` simple (génération d'écran, code d'erreur lu à part).
