using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Settings;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public sealed class SettingsPopupView : PopupViewBase
    {
        public event Action SaveRequested;
        public event Action Changed;
        [SerializeField] private Button _russian;
        [SerializeField] private Button _english;
        [SerializeField] private GameObject _russianSelected;
        [SerializeField] private GameObject _englishSelected;
        [SerializeField] private Toggle _master;
        [SerializeField] private Toggle _effects;
        [SerializeField] private Toggle _music;
        [SerializeField] private Button _save;
        [SerializeField] private TMP_Text _saveError;
        private bool _isEnglish;

        public Preferences Draft => new Preferences(_isEnglish, _master.isOn, _effects.isOn, _music.isOn);

        public void ValidateReferences()
        {
            if (_russian == null || _english == null || _russianSelected == null || _englishSelected == null
                || _master == null || _effects == null || _music == null || _save == null || _saveError == null)
                throw new InvalidOperationException("Settings popup requires all references.");
        }

        public void Bind()
        {
            _russian.onClick.AddListener(OnSelectRussian);
            _english.onClick.AddListener(OnSelectEnglish);
            _master.onValueChanged.AddListener(OnToggle);
            _effects.onValueChanged.AddListener(OnToggle);
            _music.onValueChanged.AddListener(OnToggle);
            _save.onClick.AddListener(OnSave);
        }

        public void Unbind()
        {
            _russian.onClick.RemoveListener(OnSelectRussian);
            _english.onClick.RemoveListener(OnSelectEnglish);
            _master.onValueChanged.RemoveListener(OnToggle);
            _effects.onValueChanged.RemoveListener(OnToggle);
            _music.onValueChanged.RemoveListener(OnToggle);
            _save.onClick.RemoveListener(OnSave);
        }

        public void Render(Preferences value)
        {
            _isEnglish = value.English;
            _master.SetIsOnWithoutNotify(value.Master);
            _effects.SetIsOnWithoutNotify(value.Effects);
            _music.SetIsOnWithoutNotify(value.Music);
            RenderSelection();
        }

        public void ShowError(string message)
        {
            _saveError.text = message;
            _saveError.gameObject.SetActive(string.IsNullOrEmpty(message) == false);
        }

        public void SetAudioOptionsEnabled(bool enabled)
        {
            _effects.interactable = enabled;
            _music.interactable = enabled;
        }

        public void SetSaveEnabled(bool enabled) => _save.interactable = enabled;
        private void OnSelectRussian() { _isEnglish = false; OnChanged(); }
        private void OnSelectEnglish() { _isEnglish = true; OnChanged(); }
        private void OnToggle(bool _) => OnChanged();
        private void OnSave() => SaveRequested?.Invoke();
        private void OnChanged() { RenderSelection(); Changed?.Invoke(); }

        private void RenderSelection()
        {
            _russianSelected.SetActive(_isEnglish == false);
            _englishSelected.SetActive(_isEnglish);
        }
    }
}
