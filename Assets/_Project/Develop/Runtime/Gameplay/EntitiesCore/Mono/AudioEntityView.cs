using Assets._Project.Develop.Runtime.Utilities.Audio;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono
{
    public abstract class AudioEntityView : EntityView
    {
        protected IAudioPlayer AudioPlayer { get; private set; }

        public void Initialize(IAudioPlayer audioPlayer)
            => AudioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
    }
}
