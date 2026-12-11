// Messages JSON des pubs : les noms des champs suivent ceux du serveur.
using System;
using Project.Save;

namespace Project.Ads.Json
{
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
        public SaveState save;
    }
}
