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

    [Serializable]
    public class Reward
    {
        public int coins;
        public int gems;
    }

    [Serializable]
    public class Interstitial
    {
        public bool enabled;
        public int min_interval_s;
        public int every_n_screens;
    }

    [Serializable]
    public class RewardPlacement
    {
        public string id;
        public Reward reward;
        public int daily_cap;
    }

    [Serializable]
    public class Rewarded
    {
        public bool enabled;
        public RewardPlacement[] placements;
    }

    [Serializable]
    public class AdProviderInfo
    {
        public string name;
    }

    [Serializable]
    public class AdsConfig
    {
        public Interstitial interstitial;
        public Rewarded rewarded;
        public AdProviderInfo provider;
    }

    [Serializable]
    public class HouseAd
    {
        public string id;
        public string title;
        public string body;
        public string image_url;
        public string link;
        public long starts_at;
        public long ends_at;
        public int weight;
    }

    [Serializable]
    public class HouseReply
    {
        public HouseAd[] ads;
    }

    [Serializable]
    public class RewardClaim
    {
        public string placement;
        public string nonce;
        public string signature;
    }

    [Serializable]
    public class RewardGrant
    {
        public string placement;
        public Reward reward;
        public Project.Save.SaveState save;
    }
}
