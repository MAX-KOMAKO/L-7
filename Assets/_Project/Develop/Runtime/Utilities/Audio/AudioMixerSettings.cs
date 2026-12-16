using UnityEngine.Audio;
using Assets._Project.Develop.Runtime.Utilities.Settings;

namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public sealed class AudioMixerSettings
    {
        private const float MutedDb = -80f;
        private const int ChannelsCount = 4;
        private const string MasterVolumeKey = "MasterVolume";
        private const string MusicVolumeKey = "MusicVolume";
        private const string SfxVolumeKey = "SFXVolume";
        private const string UiVolumeKey = "UIVolume";
        private readonly AudioMixer _mixer;
        private readonly string[] _keys = { MasterVolumeKey, MusicVolumeKey, SfxVolumeKey, UiVolumeKey };
        private readonly float[] _normal = new float[ChannelsCount];
        private bool _captured;

        public AudioMixerSettings(AudioMixer mixer) => _mixer = mixer;

        public bool TryApply(Preferences value)
        {
            if (_mixer == null)
                return false;

            if (_captured == false)
            {
                for (int i = 0; i < _keys.Length; i++)
                {
                    if (_mixer.GetFloat(_keys[i], out _normal[i]) == false)
                        return false;
                }

                _captured = true;
            }

            bool[] enabled = { value.Master, value.Music, value.Effects, value.Effects };
            bool success = true;

            for (int i = 0; i < _keys.Length; i++)
                success &= _mixer.SetFloat(_keys[i], enabled[i] ? _normal[i] : MutedDb);

            if (success == false)
            {
                for (int i = 0; i < _keys.Length; i++)
                    _mixer.SetFloat(_keys[i], _normal[i]);
            }

            return success;
        }
    }
}
