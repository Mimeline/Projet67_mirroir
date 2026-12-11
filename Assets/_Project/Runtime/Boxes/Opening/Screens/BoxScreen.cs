// L'écran des cartons : à l'arrivée, il ouvre la box sur le serveur (une seule fois), puis pose un carton par entrée du tirage.
// Si l'ouverture échoue, la sauvegarde est relue, l'objet d'erreur s'affiche et le toucher ramène à la pièce ; Skip reste caché jusqu'à la pose des cartons.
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
        public const string ScreenName = "box";

        [SerializeField] Transform row;
        [SerializeField] GameObject template;
        [SerializeField] Spinner loading;
        [SerializeField] GameObject error;
        [SerializeField] GameObject skip;
        [SerializeField] int room = 2;

        bool catalogReady;
        bool requesting;
        int generation;

        async void OnEnable()
        {
            var mine = ++generation;
            Clear();
            error.SetActive(false);
            skip.SetActive(false);
            loading.Show();
            catalogReady = false;
            StartCoroutine(OpeningCatalog.Load(() => catalogReady = true));
            string failure = null;
            if (!requesting && !OpeningData.HasDraw)
            {
                requesting = true;
                failure = await OpeningApi.Open(OpenSource.Take());
                if (failure != null)
                {
                    await SaveSync.Refresh();
                }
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
            if (OpeningData.HasDraw)
            {
                Build();
                return;
            }
            Stock.End();
            if (failure != null)
            {
                error.SetActive(true);
                return;
            }
            ScreenRouter.Instance.Back(room);
        }

        bool Alive(int mine)
        {
            return this != null && isActiveAndEnabled && mine == generation;
        }

        void Build()
        {
            skip.SetActive(true);
            foreach (var carton in OpeningData.Cartons)
            {
                var copy = Instantiate(
                    template,
                    row);
                copy.SetActive(true);
                copy.GetComponent<CartonView>().Show(
                    carton.kind,
                    Describe(carton));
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
                    return "+" + carton.amount;
                default:
                    return "";
            }
        }
    }
}
