namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public sealed class SilentAudioPlayer : IAudioPlayer
    {
        public void PlayExplosion() { }
        public void PlayTowerHit() { }
        public void PlayMinePlaced() { }
        public void PlayButtonClick() { }
        public void PlayResult(bool won) { }
    }
}
