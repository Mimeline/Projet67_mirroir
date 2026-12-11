// Document de sauvegarde, tel que le serveur le renvoie (JsonUtility : pas de dictionnaires, donc des listes).
// JsonUtility ne rend jamais null une classe : `opening` sans tirage a `cartons` vide, `car` sans voiture a `model` vide.
using System;

namespace Project.Save
{
    [Serializable]
    public class SaveData
    {
        public int coins;
        public int gems;
        public int level;
        public int boxes;
        public SaveCar[] cars;
        public SaveItem[] items;
        public SaveSeen[] seen;
        public SaveOpening opening;
        public SaveStats stats;
        public SaveFlag[] flags;
        public SaveSale[] sales;
    }

    [Serializable]
    public class SaveCar
    {
        public int id;
        public int slot;
        public bool showcase;
        public string model;
        public string rarity;
        public string state;
        public string windshield;
        public string engine;
        public string body;
        public string tires;
    }

    [Serializable]
    public class SaveItem
    {
        public string id;
        public int qty;
    }

    [Serializable]
    public class SaveSeen
    {
        public string id;
    }

    [Serializable]
    public class SaveStats
    {
        public int boxes_opened;
        public int cars_sold;
        public int repairs_done;
    }

    [Serializable]
    public class SaveCarton
    {
        public string kind;
        public string id;
        public int amount;
    }

    [Serializable]
    public class SaveDrawnCar
    {
        public string model;
        public string rarity;
        public string state;
        public string windshield;
        public string engine;
        public string body;
        public string tires;
    }

    [Serializable]
    public class SaveOpening
    {
        public SaveCarton[] cartons;
        public SaveDrawnCar car;
    }

    [Serializable]
    public class SaveFlag
    {
        public string key;
        public string value;
    }

    [Serializable]
    public class SaveState
    {
        public int version;
        public string hash;
        public SaveData data;
        [NonSerialized] public string raw;
    }

    [Serializable]
    public class SaveEnvelopeReply
    {
        public SaveState save;
    }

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
