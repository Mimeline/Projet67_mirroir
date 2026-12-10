// Document de sauvegarde, tel que le serveur le renvoie (JsonUtility : pas de dictionnaires, donc des listes).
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
        public SaveFlag[] flags;
        public SaveSale[] sales;
    }

    [Serializable]
    public class SaveCar
    {
        public int id;
        public int slot;
        public bool showcase;
    }

    [Serializable]
    public class SaveItem
    {
        public int id;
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
    }
}
