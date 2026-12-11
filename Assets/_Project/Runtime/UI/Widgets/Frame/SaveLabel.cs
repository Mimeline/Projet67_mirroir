// Écrit un nombre de la sauvegarde (monnaie, niveau, statistique) dans le Text du même objet.
// Se met à jour à chaque SaveSync.Changed ; sans sauvegarde, le texte du prefab reste.
using System.Globalization;
using Project.Save;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    [RequireComponent(typeof(Text))]
    public class SaveLabel : MonoBehaviour
    {
        [SerializeField] SaveField field;
        [SerializeField] string prefix;

        void OnEnable()
        {
            SaveSync.Changed += Show;
            if (SaveSync.Current != null) Show(SaveSync.Current);
        }

        void OnDisable()
        {
            SaveSync.Changed -= Show;
        }

        void Show(SaveState state)
        {
            if (state.data == null) return;
            var amount = SaveFields.Read(state.data, field);
            var spaced = amount.ToString("N0", CultureInfo.InvariantCulture).Replace(',', ' ');
            GetComponent<Text>().text = prefix + spaced;
        }
    }
}
