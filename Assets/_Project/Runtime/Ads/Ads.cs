// Façade des pubs : charge la configuration du serveur, affiche les interstitielles dues et les récompensées.
using Project.Ads.Json;
using Project.Network;
using Project.Save;
using UnityEngine;

namespace Project.Ads
{
    public static class Ads
    {
        public static IAdProvider Provider = new FakeAdProvider();

        public static AdsConfig Config { get; private set; }

        public static HouseAd[] HouseAds { get; private set; } = new HouseAd[0];

        static int screens;
        static float lastShown = float.NegativeInfinity;

        public static async Awaitable LoadConfig()
        {
            Config = await Api.Get<AdsConfig>("/ads/config");
            HouseAds = (await Api.Get<HouseReply>("/ads/house")).ads;
        }

        public static void CountScreen() => screens++;

        public static async Awaitable<bool> ShowInterstitialIfDue()
        {
            if (!IsInterstitialDue()) return false;
            screens = 0;
            lastShown = Time.realtimeSinceStartup;
            return await Provider.ShowInterstitial();
        }

        public static async Awaitable<RewardGrant> ShowRewarded(string placement)
        {
            if (Config == null || !Config.rewarded.enabled) return null;
            var result = await Provider.ShowRewarded(placement);
            if (!result.completed) return null;
            try
            {
                var grant = await Api.Post<RewardGrant>("/ads/reward", new RewardClaim
                {
                    placement = placement,
                    nonce = result.nonce,
                    signature = result.signature,
                });
                SaveSync.Apply(grant.save);
                return grant;
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Récompense refusée : {error.Code}");
                return null;
            }
        }

        static bool IsInterstitialDue()
        {
            if (Config == null || !Config.interstitial.enabled) return false;
            var rule = Config.interstitial;
            if (rule.every_n_screens > 0 && screens < rule.every_n_screens) return false;
            return Time.realtimeSinceStartup - lastShown >= rule.min_interval_s;
        }
    }
}
