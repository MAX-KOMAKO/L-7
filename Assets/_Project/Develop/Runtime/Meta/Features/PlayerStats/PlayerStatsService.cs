using Assets._Project.Develop.Runtime.Utilities.DataManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Features.PlayerStats
{
    public class PlayerStatsService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private readonly ReactiveVariable<int> _winsCount = new();
        private readonly ReactiveVariable<int> _defeatsCount = new();

        public PlayerStatsService(PlayerDataProvider playerDataProvider)
        {
            playerDataProvider.RegisterReader(this);
            playerDataProvider.RegisterWriter(this);
        }

        public IReadOnlyVariable<int> WinsCount => _winsCount;
        public IReadOnlyVariable<int> DefeatsCount => _defeatsCount;

        public void AddWin() => _winsCount.SetValueSafely(checked(_winsCount.Value + 1), Debug.LogException);

        public void AddDefeat() => _defeatsCount.SetValueSafely(checked(_defeatsCount.Value + 1), Debug.LogException);

        internal void RestoreRunStats(PlayerData snapshot)
        {
            _winsCount.SetValueSafely(snapshot.WinsCount, Debug.LogException);
            _defeatsCount.SetValueSafely(snapshot.DefeatsCount, Debug.LogException);
        }

        public void ReadFrom(PlayerData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (data.WinsCount < 0)
                throw new ArgumentOutOfRangeException(nameof(data), $"Negative saved wins count: {data.WinsCount}.");

            if (data.DefeatsCount < 0)
                throw new ArgumentOutOfRangeException(nameof(data), $"Negative saved defeats count: {data.DefeatsCount}.");

            _winsCount.Value = data.WinsCount;
            _defeatsCount.Value = data.DefeatsCount;
        }

        public void WriteTo(PlayerData data)
        {
            data.WinsCount = _winsCount.Value;
            data.DefeatsCount = _defeatsCount.Value;
        }
    }
}
