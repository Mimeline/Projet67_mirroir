// Résultat d'une pub récompensée : complétée ou non, et de quoi la prouver au serveur (nonce, signature).
namespace Project.Ads
{
    public class AdResult
    {
        public bool completed;
        public string nonce;
        public string signature;
    }
}
