namespace Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades
{
    public interface IReadOnlyPermanentUpgrades
    {
        float GetPercent(PermanentUpgradeType type);
        int FirstEnemiesCount { get; }
    }
}
