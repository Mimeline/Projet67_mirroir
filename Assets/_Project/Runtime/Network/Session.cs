// Jeton du joueur, gardé sur l'appareil (PlayerPrefs) entre deux lancements.
using UnityEngine;

namespace Project.Network
{
    public static class Session
    {
        const string TokenKey = "network.token";
        const string PlayerKey = "network.player_id";

        public static string Token => PlayerPrefs.GetString(TokenKey, "");
        public static int PlayerId => PlayerPrefs.GetInt(PlayerKey, 0);
        public static bool HasToken => Token.Length > 0;

        public static void Save(TokenReply reply)
        {
            PlayerPrefs.SetString(TokenKey, reply.token);
            PlayerPrefs.SetInt(PlayerKey, reply.player_id);
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(TokenKey);
            PlayerPrefs.DeleteKey(PlayerKey);
            PlayerPrefs.Save();
        }
    }
}
