// En-tête de la pièce Vente : le nombre de ventes, et le texte affiché quand il n'y en a aucune.
using Project.Save;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Rows
{
    public class SaleSummary : MonoBehaviour
    {
        [SerializeField] Text total;
        [SerializeField] GameObject empty;

        void OnEnable()
        {
            SaveSync.Changed += Show;
            Show(SaveSync.Current);
        }

        void OnDisable()
        {
            SaveSync.Changed -= Show;
        }

        void Show(SaveState state)
        {
            var count = state?.data?.sales?.Length ?? 0;
            total.text = count.ToString();
            empty.SetActive(count == 0);
        }
    }
}
