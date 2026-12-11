namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public interface IAudioPlayer
    {
        void PlayExplosion();
        void PlayTowerHit();
        void PlayMinePlaced();
        void PlayButtonClick();
        void PlayResult(bool won);
    }
}
