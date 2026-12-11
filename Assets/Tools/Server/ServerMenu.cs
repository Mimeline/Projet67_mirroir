// Menu Outils > Serveur : choisir le serveur de jeu de l'éditeur (la prod, l'adresse locale ou une autre adresse).
using UnityEditor;

namespace Tools.Server
{
    public static class ServerMenu
    {
        const string ProdPath = "Outils/Serveur/Prod";
        const string LocalPath = "Outils/Serveur/Adresse locale";
        const string OtherPath = "Outils/Serveur/Autre adresse…";

        [MenuItem(ProdPath)]
        static void Prod()
        {
            ServerAddress.Set("");
        }

        [MenuItem(LocalPath)]
        static void Local()
        {
            ServerAddress.Set(ServerAddress.Local);
        }

        [MenuItem(OtherPath)]
        static void Other()
        {
            ServerWindow.Open();
        }

        [MenuItem(ProdPath, true)]
        [MenuItem(LocalPath, true)]
        [MenuItem(OtherPath, true)]
        static bool Check()
        {
            var current = ServerAddress.Current;
            Menu.SetChecked(ProdPath, current == "");
            Menu.SetChecked(LocalPath, current == ServerAddress.Local);
            Menu.SetChecked(OtherPath, current != "" && current != ServerAddress.Local);
            return true;
        }
    }
}
