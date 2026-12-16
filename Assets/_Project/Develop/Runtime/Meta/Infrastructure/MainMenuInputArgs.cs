using Assets._Project.Develop.Runtime.Utilities.SceneManagment;

namespace Assets._Project.Develop.Runtime.Meta.Infrastructure
{
    public class MainMenuInputArgs : IInputSceneArgs
    {
        public MainMenuInputArgs(bool openLevelSelection)
        {
            OpenLevelSelection = openLevelSelection;
        }

        public bool OpenLevelSelection { get; }
    }
}
