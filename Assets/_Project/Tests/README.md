# Tests

Tests de comportement du client, en EditMode, sur la logique pure (sans scène). Ils sont dans l'assembly `Project.Tests` (`Project.Tests.asmdef`, Éditeur seul), qui référence `Project.Runtime`.

- `Boxes/` : le choix par défaut de la voiture à la fin d'une box (`OpeningChoices`).
- `Common/` : les libellés des états et des raretés (`CarLabels`).
- `Repairs/` : le temps restant du minuteur (`RepairCountdown`) et son recalage sur `ServerClock` ; `CountdownFixture` est la base commune.
- `Save/` : l'abandon d'une sauvegarde de version plus ancienne (`SaveSync.Apply`).

## Lancement

`-runTests` ne se combine pas avec `-quit` : `compile.sh` ne sert pas ici. Sous le verrou des compilations :

```
flock /data/nuit/compile.lock /data/Unity/Hub/Editor/6000.0.85f2/Editor/Unity -batchmode -nographics -projectPath /data/nuit/VendezVotreVoiture -runTests -testPlatform EditMode -testResults /data/nuit/rapports/passe-4/tests-editmode.xml -logFile /tmp/k23-tests.log
```

Le résultat est le XML NUnit donné à `-testResults`.

## Pourquoi

- D34 (décision de la nuit) : `com.unity.test-framework` en EditMode, sur la logique pure.
- Les tests du minuteur utilisent une tolérance : `Left` s'écoule avec `Time.realtimeSinceStartup`.
- `SaveSync.Apply` écrit le cache local (`LocalSave`) ; le test remet `SaveSync` à zéro par réflexion sur `Reset`, qui est privée.
