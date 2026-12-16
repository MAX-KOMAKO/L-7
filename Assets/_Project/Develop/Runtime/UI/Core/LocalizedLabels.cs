using System;
using TMPro;
using UnityEngine;
using Assets._Project.Develop.Runtime.Utilities.Settings;

namespace Assets._Project.Develop.Runtime.UI.Core
{

    public sealed class LocalizedLabels : MonoBehaviour
    {
        [Serializable]
        private class Entry
        {
            public TMP_Text Target;
            [TextArea] public string Russian;
            [TextArea] public string English;
        }

        [SerializeField] private Entry[] _entries;
        private LocalizationService _localization;

        public void Initialize(LocalizationService localization)
        {
            if (_localization != null)
                _localization.Changed -= OnLanguageChanged;
            _localization = localization;
            _localization.Changed += OnLanguageChanged;
            OnLanguageChanged();
        }

        private void OnLanguageChanged()
        {
            if (_entries == null)
                return;
            foreach (Entry entry in _entries)
                if (entry != null && entry.Target != null)
                    entry.Target.text = _localization.Text(entry.Russian, entry.English);
        }

        private void OnDestroy()
        {
            if (_localization != null)
                _localization.Changed -= OnLanguageChanged;
        }
    }
}
