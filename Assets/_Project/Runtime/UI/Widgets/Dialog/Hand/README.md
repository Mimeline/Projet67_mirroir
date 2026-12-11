# Hand

La main du dialogue, qui désigne un élément à toucher.

- `Hand.cs` : `PointAt(cibles)` la pose au-dessus de chaque cible tour à tour (pointe en bas) en pulsant vers elle, au-dessus de tout, bulle comprise ; `Hide()` la cache ; `Holding` dit qu'elle désigne une cible ; `Busy` (statique) dit qu'une main attend un toucher, pour que `OpeningApi.Open` attende que l'étape touchée soit signalée avant d'ouvrir ; `Finished` signale que la dernière cible a été touchée, même si le toucher change aussitôt de lieu et fait cacher la main.
- `HandSteps.cs` : l'enchaînement des cibles (`Next`, `Lost`, `Stop`), en `partial class Hand` : ces méthodes partagent l'état de `Hand` (cibles en attente, cible courante).

Si la cible courante est masquée alors qu'il en reste d'autres, elle passe à la suivante. Si c'est la dernière et qu'un appui a eu lieu dessus (le toucher l'a masquée, comme `Speedup`), la main finit ; sans appui, elle attend.

Tant qu'elle désigne une cible, seule cette cible reçoit les entrées (`InputFocus`) ; dès qu'elle est touchée, la main passe à la suivante, puis disparaît et libère les entrées.
