using Assets._Project.Develop.Runtime.Utilities.DataManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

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

        public void AddWin() => _winsCount.Value++;

        public void AddDefeat() => _defeatsCount.Value++;

        public void ReadFrom(PlayerData data)
        {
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
