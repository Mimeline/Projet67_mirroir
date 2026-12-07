// Messages JSON échangés avec le serveur : les noms des champs suivent ceux du serveur.
using System;

namespace Project.Network
{
    [Serializable]
    public class Empty
    {
    }

    [Serializable]
    public class ErrorReply
    {
        public string error;
    }

    [Serializable]
    public class TimeReply
    {
        public long unix_ms;
    }

    [Serializable]
    public class TokenReply
    {
        public int player_id;
        public string token;
    }

    [Serializable]
    public class RegisterRequest
    {
        public string pseudo;
        public string email;
        public string password;
    }

    [Serializable]
    public class LoginRequest
    {
        public string login;
        public string password;
    }

    [Serializable]
    public class Providers
    {
        public bool password;
        public bool google;
        public bool apple;
    }

    [Serializable]
    public class Profile
    {
        public int id;
        public string pseudo;
        public int coins;
        public int gems;
        public int level;
        public bool guest;
    }

    [Serializable]
    public class Car
    {
        public int id;
        public int slot;
        public bool showcase;
    }

    [Serializable]
    public class Garage
    {
        public Car[] cars;
    }

    [Serializable]
    public class Item
    {
        public int id;
    }

    [Serializable]
    public class Inventory
    {
        public Item[] items;
    }
}
