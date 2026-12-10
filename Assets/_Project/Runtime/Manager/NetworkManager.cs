// Composant de l'objet Boot : lien avec le serveur du jeu. Au démarrage, crée l'invité si besoin
// et cale l'horloge du jeu sur celle du serveur, qui fait foi pour le temps réel.
using System;
using Project.Network;
using Project.Save;
using UnityEngine;

namespace Project.Manager
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        [SerializeField] string serverUrl = "https://gamesrv.selixy.dev";

        long clockOffsetMs;

        public bool Connected { get; private set; }

        public DateTime ServerNow
        {
            get
            {
                var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + clockOffsetMs;
                return DateTimeOffset.FromUnixTimeMilliseconds(now).UtcDateTime;
            }
        }

        void Awake()
        {
            Instance = this;
            Api.BaseUrl = serverUrl;
        }

        async void Start()
        {
            try
            {
                await SyncClock();
                await Accounts.EnsurePlayer();
                if (Session.HasToken) await CheckSession();
                Connected = true;
                await Ads.Ads.LoadConfig();
                await Events.EventSteps.Load();
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Connexion au serveur incomplète : {error.Message}");
            }
            await SaveSync.SyncAtStartup();
        }

        public async Awaitable SyncClock()
        {
            var sent = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var reply = await Api.Get<TimeReply>("/time");
            var received = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            clockOffsetMs = reply.unix_ms - (sent + received) / 2;
        }

        async Awaitable CheckSession()
        {
            try
            {
                await Accounts.Me();
            }
            catch (ApiException error) when (error.Status == 401)
            {
                Session.Clear();
                await Accounts.EnsurePlayer();
            }
        }
    }
}
