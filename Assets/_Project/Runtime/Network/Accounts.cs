// Le joueur côté serveur : invité au premier lancement, création de compte, connexion, profil et possessions.
using UnityEngine;

namespace Project.Network
{
    public static class Accounts
    {
        public static async Awaitable EnsurePlayer()
        {
            if (Session.HasToken) return;
            Session.Save(await Api.Post<TokenReply>("/players", new Empty()));
        }

        public static Awaitable<Empty> Register(string pseudo, string email, string password) => Api.Post<Empty>(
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

        public static Awaitable<Garage> Garage() => Api.Get<Garage>("/garage");
    }
}
