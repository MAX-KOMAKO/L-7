using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public sealed class AudioButtonClick : MonoBehaviour
    {
        public void Play() => AudioManager.Instance?.PlayButtonClick();
    }
}
