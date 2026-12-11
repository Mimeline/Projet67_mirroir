// Chemins des scènes du jeu : l'unique définition, utilisée par SceneManager, Boot et l'outil de création.
namespace Project.Manager
{
    public static class SceneNames
    {
        public const string Root = "Assets/_Project/Scenes/Root.unity";
        public const string Enviro = "Assets/_Project/Scenes/Enviro/Env.unity";
        public const string Ui = "Assets/_Project/Scenes/UI/UI.unity";

        public static readonly string[] All =
        {
            Root,
            Enviro,
            Ui
        };
    }
}
