// L'écran des cartons d'une box : à l'arrivée, il ouvre la box sur le serveur, puis pose un carton par entrée du tirage.
// Le modèle de carton est hors de la rangée (Cartons) : il sert de copie, et le nombre de cartons vient du tirage.
using Project.Boxes.Opening.Data;
using Project.Save;
using UnityEngine;

namespace Project.Boxes.Opening.Screens
{
    public class BoxScreen : MonoBehaviour
    {
        [SerializeField] Transform row;
        [SerializeField] GameObject template;

        bool catalogReady;

        async void OnEnable()
        {
            catalogReady = false;
            StartCoroutine(OpeningCatalog.Load(() => catalogReady = true));
            var opened = await OpeningApi.Open(OpenSource.Take());
            while (!catalogReady)
            {
                await Awaitable.NextFrameAsync();
            }
            if (opened)
            {
                Build();
            }
            else
            {
                Stock.End();
            }
        }

        void Build()
        {
            Clear();
            foreach (var carton in OpeningData.Cartons)
            {
                var copy = Instantiate(
                    template,
                    row);
                copy.SetActive(true);
                copy.GetComponent<CartonView>().Show(Describe(carton));
            }
        }

        void Clear()
        {
            for (var index = row.childCount - 1; index >= 0; index--)
            {
                Destroy(row.GetChild(index).gameObject);
            }
        }

        static string Describe(SaveCarton carton)
        {
            switch (carton.kind)
            {
                case OpeningData.KindItem:
                    return OpeningCatalog.ItemName(carton.id);
                case OpeningData.KindCoins:
                case OpeningData.KindGems:
                    return carton.amount.ToString();
                default:
                    return "";
            }
        }
    }
}
