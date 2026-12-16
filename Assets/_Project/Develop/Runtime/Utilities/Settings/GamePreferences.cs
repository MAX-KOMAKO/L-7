using System;
using UnityEngine;
using Assets._Project.Develop.Runtime.Infrastructure.DI;

namespace Assets._Project.Develop.Runtime.Utilities.Settings
{
    public sealed class GamePreferences : IInitializable
    {
        private const string Key = "L11.DevicePreferences.v1";
        private const int MasterMask = 1;
        private const int EffectsMask = 2;
        private const int MusicMask = 4;
        private const int EnglishMask = 8;
        private const int DefaultValue = MasterMask | EffectsMask | MusicMask;
        private const int AllMask = DefaultValue | EnglishMask;

        public event Action Changed;

        public Preferences Current { get; private set; } = Decode(DefaultValue);

        public void Initialize()
        {
            try
            {
                Current = Decode(PlayerPrefs.GetInt(Key, DefaultValue));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Current = Decode(DefaultValue);
            }
        }

        public bool TrySave(Preferences value)
        {
            int previous = Encode(Current);

            try
            {
                PlayerPrefs.SetInt(Key, Encode(value));
                PlayerPrefs.Save();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);

                try
                {
                    PlayerPrefs.SetInt(Key, previous);
                }
                catch (Exception restoreException)
                {
                    Debug.LogException(restoreException);
                }

                return false;
            }

            Current = value;
            Action listeners = Changed;

            if (listeners != null)
            {
                foreach (Action listener in listeners.GetInvocationList())
                {
                    try
                    {
                        listener();
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                }
            }

            return true;
        }

        private static int Encode(Preferences value) => (value.Master ? MasterMask : 0) | (value.Effects ? EffectsMask : 0)
            | (value.Music ? MusicMask : 0) | (value.English ? EnglishMask : 0);

        private static Preferences Decode(int value)
        {
            int preferencesValue = value;

            if (value < 0 || value > AllMask)
            {
                Debug.LogWarning($"Некорректное значение настроек устройства '{Key}': {value}. Используются настройки по умолчанию.");
                preferencesValue = DefaultValue;
            }

            return new Preferences((preferencesValue & EnglishMask) != 0, (preferencesValue & MasterMask) != 0,
                (preferencesValue & EffectsMask) != 0, (preferencesValue & MusicMask) != 0);
        }
    }
}
