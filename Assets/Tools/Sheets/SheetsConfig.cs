// Le Google Sheet à lire : son identifiant, ses onglets (nom et gid) et le dossier des JSON produits.
// Le Sheet doit être partagé en lecture par lien.
namespace Tools.Sheets
{
    public static class SheetsConfig
    {
        public const string SpreadsheetId = "14QNdr3maSxcEjW7veu32J2Fkg4nxD0GxVWGKqDEzD0k";
        public const string Output = "Assets/StreamingAssets/Sheets";

        public static readonly Tab[] Tabs =
        {
            new Tab("Dialogs", 101),
            new Tab("Poses", 102),
            new Tab("Expressions", 103)
        };

        public static string Url(int gid)
        {
            return "https://docs.google.com/spreadsheets/d/" + SpreadsheetId + "/export?format=csv&gid=" + gid;
        }

        public readonly struct Tab
        {
            public readonly string name;
            public readonly int gid;

            public Tab(string name, int gid)
            {
                this.name = name;
                this.gid = gid;
            }
        }
    }
}
