// L'écran des cartons : à l'arrivée, il ouvre la box sur le serveur (une seule fois), puis pose un carton par entrée du tirage.
// Le modèle de carton est hors de la rangée (Cartons) : il sert de copie, et le nombre de cartons vient du tirage.
using Project.Boxes.Opening.Data;
using Project.Save;
using Project.UI;
using Project.UI.Loading;
using UnityEngine;

namespace Project.Boxes.Opening.Screens
{
    public class BoxScreen : MonoBehaviour
    {
        [SerializeField] Transform row;
        [SerializeField] GameObject template;
        [SerializeField] Spinner loading;
        [SerializeField] int room = 2;

        bool catalogReady;
        bool requesting;
        int generation;

        async void OnEnable()
        {
            var mine = ++generation;
            Clear();
            loading.Show();
            catalogReady = false;
            StartCoroutine(OpeningCatalog.Load(() => catalogReady = true));
            if (!requesting && OpeningData.Cartons.Length == 0)
            {
                requesting = true;
                await OpeningApi.Open(OpenSource.Take());
                requesting = false;
            }
            while ((requesting || !catalogReady) && Alive(mine))
            {
                await Awaitable.NextFrameAsync();
            }
            if (!Alive(mine))
            {
                return;
            }
            loading.Hide();
            if (OpeningData.Cartons.Length == 0)
            {
                Stock.End();
                ScreenRouter.Instance.Back(room);
                return;
            }
            Build();
        }

        bool Alive(int mine)
        {
            return this != null && isActiveAndEnabled && mine == generation;
        }

        void Build()
        {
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
