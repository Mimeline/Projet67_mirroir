// Une ligne d'item de l'écran de fin : son nom, sa quantité, et le choix garder ou vendre (ordre dans OpeningIndex).
// Le choix part dans OpeningChoices à chaque changement ; garder est sélectionné au départ.
using System.Collections.Generic;
using Project.Boxes.Opening.Data;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class FinItemRow : MonoBehaviour
    {
        [SerializeField] Text label;
        [SerializeField] Choice choice;

        public static void Fill(
            Transform parent,
            GameObject template,
            List<GameObject> rows)
        {
            foreach (var row in rows)
            {
                Destroy(row);
            }
            rows.Clear();
            foreach (var id in OpeningCounts.ItemIds())
            {
                var copy = Instantiate(template, parent);
                copy.SetActive(true);
                rows.Add(copy);
                copy.GetComponent<FinItemRow>().Show(
                    id,
                    OpeningCatalog.ItemName(id),
                    OpeningCounts.Quantity(id));
            }
        }

        public void Show(
            string id,
            string name,
            int quantity)
        {
            label.text = quantity > 1 ? name + " x" + quantity : name;
            choice.Changed += index =>
            {
                OpeningChoices.SetItem(
                    id,
                    OpeningIndex.ToChoice(
                        index,
                        OpeningChoices.Sell));
            };
            choice.Select(OpeningIndex.Keep);
        }
    }
}
