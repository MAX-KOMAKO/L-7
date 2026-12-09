using Assets._Project.Develop.Runtime.UI.Core;
using TMPro;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class L7GameplayHudView : MonoBehaviour, IView
    {
        [SerializeField] private TMP_Text _health;
        [SerializeField] private TMP_Text _gold;
        [SerializeField] private TMP_Text _wave;
        [SerializeField] private TMP_Text _restTimer;
        [SerializeField] private TMP_Text _result;

        public void ShowHealth(float current, float maximum) => _health.SetText("Building HP: {0}/{1}", current, maximum);

        public void ShowGold(int amount) => _gold.SetText("Gold: {0}", amount);

        public void ShowWave(int current, int total) => _wave.SetText("Wave: {0}/{1}", current, total);

        public void ShowRestTime(float seconds) => _restTimer.SetText("Rest: {0} s", Mathf.CeilToInt(Mathf.Max(0, seconds)));

        public void SetRestVisible(bool visible) => _restTimer.gameObject.SetActive(visible);

        public void ShowResult(string message)
        {
            _result.text = message;
            _result.gameObject.SetActive(string.IsNullOrEmpty(message) == false);
        }
    }
}
