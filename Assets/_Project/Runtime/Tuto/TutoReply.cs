// Réponse de POST /tuto/advance : la nouvelle étape et la sauvegarde mise à jour par le serveur.
using System;
using Project.Save;

namespace Project.Tuto
{
    [Serializable]
    public class TutoReply
    {
        public string step;
        public SaveState save;
    }

    [Serializable]
    public class TutoFinished
    {
        public string step;
    }
}
