using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Utilities.DataManagment
{
    public class PlayerData : ISaveData
    {
        public Dictionary<CurrencyTypes, int> WalletData;
        public List<int> CompletedLevels;
        public Dictionary<int, int> CampaignBestStars;
        public int WinsCount;
        public int DefeatsCount;
        public Dictionary<PermanentUpgradeType, int> PermanentUpgradeLevels;
        public Dictionary<PermanentUpgradeType, int> PermanentUpgradeCharges;
    }
}
