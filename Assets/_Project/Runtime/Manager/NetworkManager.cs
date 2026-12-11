// Composant de l'objet Boot : lien avec le serveur du jeu. Au démarrage, crée l'invité si besoin
// et cale l'horloge du jeu sur celle du serveur, puis lit la sauvegarde. Chaque étape qui échoue est réessayée à délai croissant.
using System;
using Project.Common.Clock;
using Project.Events.Steps;
using Project.Network;
using Project.Save;
using UnityEngine;

namespace Project.Manager
{
    public class NetworkManager : MonoBehaviour
    {
        const float FirstDelaySeconds = 2f;
        const float MaxDelaySeconds = 30f;

        [SerializeField] string serverUrl = "https://gamesrv.selixy.dev";

        public static NetworkManager Instance { get; private set; }

        public static string TestUrl { get; set; }

        public bool Connected { get; private set; }

        void Awake()
        {
            Instance = this;
            Api.BaseUrl = string.IsNullOrEmpty(TestUrl) ? serverUrl : TestUrl;
        }

        async void Start()
        {
            await Attempt(ClockSync.Run);
            await Attempt(Online);
        }

        async Awaitable Online()
        {
            await Accounts.EnsurePlayer();
            Connected = true;
            await SaveSync.SyncAtStartup();
            await Attempt(Ads.Ads.LoadConfig);
            await Attempt(EventSteps.Load);
        }

        async Awaitable Attempt(Func<Awaitable> step, float delay = 0f)
        {
            if (delay > 0f) await Awaitable.WaitForSecondsAsync(delay);
            if (this == null) return;
            try
            {
                await step();
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Connexion au serveur incomplète : {error.Message}");
                _ = Attempt(step, delay == 0f ? FirstDelaySeconds : Mathf.Min(delay * 2f, MaxDelaySeconds));
            }
        }
    }
}
