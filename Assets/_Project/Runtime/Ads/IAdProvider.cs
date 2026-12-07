// Fournisseur de pubs : affiche une interstitielle, ou une récompensée qui rend son résultat.
using UnityEngine;

namespace Project.Ads
{
    public interface IAdProvider
    {
        Awaitable<bool> ShowInterstitial();

        Awaitable<AdResult> ShowRewarded(string placement);
    }
}
