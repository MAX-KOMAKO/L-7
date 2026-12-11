using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class L7GameplayHudView : MonoBehaviour, IView
    {
        private static readonly Color32 VictoryColor = new(104, 234, 255, 255);
        private static readonly Color32 DefeatColor = new(255, 112, 156, 255);

        [SerializeField] private TMP_Text _health;
        [SerializeField] private TMP_Text _gold;
        [SerializeField] private TMP_Text _wave;
        [SerializeField] private TMP_Text _restTimer;
        [SerializeField] private TMP_Text _result;
        [SerializeField] private Image _resultFrame;
        [SerializeField] private Outline _resultGlow;

        public void ShowHealth(float current, float maximum) => _health.SetText("Building HP: {0}/{1}", current, maximum);

        public void ShowGold(int amount) => _gold.SetText("Gold: {0}", amount);

        public void ShowWave(int current, int total) => _wave.SetText("Wave: {0}/{1}", current, total);

        public void ShowRestTime(float seconds) => _restTimer.SetText("Rest: {0} s", Mathf.CeilToInt(Mathf.Max(0, seconds)));

        public void SetRestVisible(bool visible) => _restTimer.gameObject.SetActive(visible);

        public void ShowResult(string message)
        {
            bool visible = string.IsNullOrEmpty(message) == false;
            if (visible && _result.text != message)
            {
                AudioManager.Instance?.PlayResult(message == "Victory");
            }

            _result.text = message;
            if (visible)
            {
                Color32 accent = message == "Defeat" ? DefeatColor : VictoryColor;
                _result.color = accent;
                _resultFrame.color = accent;

                Color glow = accent;
                glow.a = 0.16f;
                _resultGlow.effectColor = glow;
            }

            _resultFrame.gameObject.SetActive(visible);
        }
    }
}
