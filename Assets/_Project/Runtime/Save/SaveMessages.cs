// Messages de la sauvegarde échangés avec le serveur : GET /save et POST /save.
using System;

namespace Project.Save
{
    [Serializable]
    public class SaveReply
    {
        public int version;
        public string hash;
        public SaveData data;
    }

    [Serializable]
    public class SaveRequest
    {
        public int base_version;
        public SaveData data;
    }
}
