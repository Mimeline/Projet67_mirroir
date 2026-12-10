// Une vente de la clé sales de la sauvegarde, et les offres reçues sur cette vente (noms des champs du serveur).
using System;

namespace Project.Save
{
    [Serializable]
    public class SaveSale
    {
        public string car;
        public int price;
        public long listed_ms;
        public SaveOffer[] offers;
    }

    [Serializable]
    public class SaveOffer
    {
        public string buyer;
        public int price;
        public long at_ms;
    }
}
