using System;

namespace Assets._Project.Develop.Runtime.Utilities.Settings
{
    public sealed class LocalizationService
    {
        private readonly GamePreferences _preferences;

        public LocalizationService(GamePreferences preferences) => _preferences = preferences;

        public bool IsEnglish => _preferences.Current.English;

        public string Text(string russian, string english) => IsEnglish ? english : russian;
        public event Action Changed
        {
            add => _preferences.Changed += value;
            remove => _preferences.Changed -= value;
        }
    }
}
