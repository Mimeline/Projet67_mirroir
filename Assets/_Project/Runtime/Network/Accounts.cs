// Le joueur côté serveur : invité au premier lancement (jeton vérifié par /me, recréé si le serveur le refuse), création de compte, connexion, profil.
// Dans l'éditeur, EnsurePlayer prend le compte éditeur du serveur, remis à zéro à chaque Play : le tuto se rejoue sans fin.
// Providers dit quels modes de connexion sont disponibles (Google et Apple prévus, grisés tant qu'ils sont faux).
using UnityEngine;

namespace Project.Network
{
    public static class Accounts
    {
        public static async Awaitable EnsurePlayer()
        {
            if (Application.isEditor)
            {
                Session.Save(await Api.Post<TokenReply>("/account/editor", new Empty()));
                return;
            }
            if (Session.HasToken)
            {
                try
                {
                    await Me();
                    return;
                }
                catch (ApiException error) when (error.Status == 401)
                {
                    Session.Clear();
                }
            }
            Session.Save(await Api.Post<TokenReply>("/players", new Empty()));
        }

        public static Awaitable<Empty> Register(
            string pseudo,
            string email,
            string password) => Api.Post<Empty>(
            "/account/register",
            new RegisterRequest
            {
                pseudo = pseudo,
                email = email,
                password = password,
            });

        public static async Awaitable Login(string login, string password)
        {
            var request = new LoginRequest
            {
                login = login,
                password = password,
            };
            Session.Save(await Api.Post<TokenReply>("/account/login", request));
        }

        public static Awaitable<Profile> Me() => Api.Get<Profile>("/me");

        public static Awaitable<Providers> Providers() => Api.Get<Providers>("/account/providers");
    }
}
