using System;

namespace Assets._Project.Develop.Runtime.Utilities.Settings
{
    public readonly struct Preferences : IEquatable<Preferences>
    {
        public Preferences(bool english, bool master, bool effects, bool music)
        {
            English = english;
            Master = master;
            Effects = effects;
            Music = music;
        }

        public bool English { get; }
        public bool Master { get; }
        public bool Effects { get; }
        public bool Music { get; }

        public bool Equals(Preferences other) => English == other.English && Master == other.Master
            && Effects == other.Effects && Music == other.Music;

        public override bool Equals(object obj) => obj is Preferences other && Equals(other);

        public override int GetHashCode() => (English, Master, Effects, Music).GetHashCode();
    }
}
