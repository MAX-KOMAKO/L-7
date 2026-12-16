using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.LevelSelect
{
    public class LevelCardView : MonoBehaviour, IView
    {
        public event Action Clicked;

        [SerializeField] private Button _button;
        [SerializeField] private CanvasGroup _content;
        [SerializeField] private TMP_Text _number;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _multiplier;
        [SerializeField] private GameObject _lockedIcon;
        [SerializeField] private GameObject _selectionHighlight;
        [SerializeField] private GameObject[] _earnedStars;
        [SerializeField, Range(0, 1)] private float _lockedAlpha = 0.5f;

        private void OnEnable() => _button.onClick.AddListener(OnClick);

        private void OnDisable() => _button.onClick.RemoveListener(OnClick);

        public void ValidateReferences(int starsCount)
        {
            if (_button == null || _content == null || _number == null || _title == null || _multiplier == null
                || _lockedIcon == null || _selectionHighlight == null || _earnedStars == null || _earnedStars.Length != starsCount)
                throw new InvalidOperationException("Missing level card references.");

            foreach (GameObject star in _earnedStars)
                if (star == null)
                    throw new InvalidOperationException("Missing level card star.");
        }

        public void Show(string number, string title, string multiplier, int stars, bool unlocked, bool interactable)
        {
            _number.text = number;
            _title.text = title;
            _multiplier.text = multiplier;
            _content.alpha = unlocked ? 1 : _lockedAlpha;
            _lockedIcon.SetActive(unlocked == false);
            _button.interactable = interactable;

            for (int i = 0; i < _earnedStars.Length; i++)
                _earnedStars[i].SetActive(i < stars);
        }

        public void SetSelected(bool selected) => _selectionHighlight.SetActive(selected);

        private void OnClick() => Clicked?.Invoke();
    }
}
