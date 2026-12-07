# Ads

Pubs du jeu : interstitielles, pubs récompensées et annonces maison. Le fournisseur de pubs est remplaçable ; la configuration vient du serveur (`GET /ads/config`, `GET /ads/house`, `POST /ads/reward`, voir `GameSrv/src/routes/README.md`).

- `Ads.cs` : façade statique. `Ads.LoadConfig()` charge la configuration et les annonces maison (à appeler une fois au démarrage, ses erreurs remontent). `Ads.CountScreen()` compte un écran. `Ads.ShowInterstitialIfDue()` affiche une interstitielle si la configuration le permet (activée, intervalle minimal, un écran sur N) et rend vrai si elle a été montrée. `Ads.ShowRewarded(placement)` montre la pub, envoie la preuve au serveur et rend la récompense (`RewardGrant`), créditée par le serveur dans la sauvegarde, que la façade applique au cache (`SaveSync.Apply`), ou `null` si la pub n'est pas allée à son terme, si les pubs récompensées sont désactivées ou si le serveur refuse. `Ads.HouseAds` garde les annonces maison actives.
- `Ads.Provider` : le fournisseur utilisé, `FakeAdProvider` par défaut.
- `IAdProvider.cs` : interface d'un fournisseur (`ShowInterstitial`, `ShowRewarded`).
- `AdResult.cs` : résultat d'une pub récompensée (`completed`, `nonce`, `signature`).
- `FakeAdProvider.cs` : fournisseur factice, sans compte de régie : chaque pub attend une seconde et se termine, avec un nonce aléatoire et une signature vide.

Les messages JSON des pubs sont dans `Network/Messages.cs` (fin du fichier).

## Pourquoi

- Elle a dit : « préparer le serveur pour émettre des pubs ; après, où les mettre, ce sera au gamedev de le faire (mais oui, prévoir aussi les pubs maison) ».
