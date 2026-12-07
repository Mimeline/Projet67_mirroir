// Fournisseur factice, en attendant les comptes de régie : chaque pub attend une seconde et se termine.
using System;
using UnityEngine;

namespace Project.Ads
{
    public class FakeAdProvider : IAdProvider
    {
        const float FakeDelaySeconds = 1f;

        public async Awaitable<bool> ShowInterstitial()
        {
            Debug.Log("Pub factice : interstitielle");
            await Awaitable.WaitForSecondsAsync(FakeDelaySeconds);
            return true;
        }

        public async Awaitable<AdResult> ShowRewarded(string placement)
        {
            Debug.Log($"Pub factice : récompensée ({placement})");
            await Awaitable.WaitForSecondsAsync(FakeDelaySeconds);
            return new AdResult
            {
                completed = true,
                nonce = Guid.NewGuid().ToString("N"),
                signature = "",
            };
        }
    }
}
