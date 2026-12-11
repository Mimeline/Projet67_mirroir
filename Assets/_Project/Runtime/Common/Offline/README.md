# Offline

- `OfflineNotice.cs` : l'objet « hors ligne », défini une fois dans la scène `UI` (enfant de `Frame`). Son texte (« Lorem ipsum », 14, couleur `Palette.Error`) est affiché tant que `NetworkManager.Connected` est faux ou que `SheetStore.Failed` est vrai.

Pourquoi : décision de la nuit, à valider par Selixy : un seul objet visible par écran racine pour l'état hors ligne et l'échec de `/sheets`, texte « Lorem ipsum ».
