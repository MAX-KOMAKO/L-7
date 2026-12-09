namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public interface IPauseService
    {
        bool IsPaused { get; }
        void Pause();
        void Unpause();
    }
}
