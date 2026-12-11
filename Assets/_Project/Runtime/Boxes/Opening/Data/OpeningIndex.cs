// Lien entre l'ordre des deux choix d'une pastille (garder en premier, l'autre en second) et le choix envoyé au serveur.
namespace Project.Boxes.Opening.Data
{
    public static class OpeningIndex
    {
        public const int Keep = 0;
        public const int Other = 1;

        public static string ToChoice(int index, string other)
        {
            return index == Keep ? OpeningChoices.Keep : other;
        }

        public static int FromChoice(string choice)
        {
            return choice == OpeningChoices.Keep ? Keep : Other;
        }
    }
}
