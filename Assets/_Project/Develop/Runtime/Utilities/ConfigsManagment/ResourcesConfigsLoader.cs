using Assets._Project.Develop.Runtime.Configs.Gameplay.Building;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Mines;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Puddles;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using Assets._Project.Develop.Runtime.Configs.Meta.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Configs.Meta.DiamondShop;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utilities.ConfigsManagment
{
    public class ResourcesConfigsLoader : IConfigsLoader
    {
        private const string PermanentUpgradesConfigPath = "Configs/Meta/PermanentUpgrades/PermanentUpgradesConfig";
        private const string DiamondShopConfigPath = "Configs/Meta/DiamondShop/DiamondShopConfig";
        private const string PlayerExplosionConfigPath = "Configs/Gameplay/Building/PlayerExplosionConfig";
        private const string MineConfigPath = "Configs/Gameplay/Mines/MineConfig";
        private const string ProjectileConfigPath = "Configs/Gameplay/Entities/ProjectileConfig";
        private const string TurretConfigPath = "Configs/Gameplay/Entities/TurretConfig";
        private const string PuddleConfigPath = "Configs/Gameplay/Puddles/PuddleConfig";
        private const string StartWalletConfigPath = "Configs/Meta/Wallet/StartWalletConfig";
        private const string CurrencyIconsConfigPath = "Configs/Meta/Wallet/CurrencyIconsConfig";
        private const string LevelsListConfigPath = "Configs/Gameplay/Levels/LevelsListConfig";
        private const string HeroConfigPath = "Configs/Gameplay/Entities/Characters/HeroConfig";

        private readonly ResourcesAssetsLoader _resources;

        private readonly Dictionary<Type, string> _configsResourcesPaths = new()
        {
            {typeof(PermanentUpgradesConfig), PermanentUpgradesConfigPath },
            {typeof(DiamondShopConfig), DiamondShopConfigPath },
            {typeof(StartWalletConfig), StartWalletConfigPath },
            {typeof(CurrencyIconsConfig), CurrencyIconsConfigPath },
            {typeof(LevelsListConfig), LevelsListConfigPath },
            {typeof(HeroConfig), HeroConfigPath },
            {typeof(PlayerExplosionConfig), PlayerExplosionConfigPath },
            {typeof(MineConfig), MineConfigPath },
            {typeof(ProjectileConfig), ProjectileConfigPath },
            {typeof(TurretConfig), TurretConfigPath },
            {typeof(PuddleConfig), PuddleConfigPath },
        };

        public ResourcesConfigsLoader(ResourcesAssetsLoader resources)
        {
            _resources = resources;
        }

        public IEnumerator LoadAsync(Action<Dictionary<Type, object>> onConfigsLoaded)
        {
            Dictionary<Type, object> loadedConfigs = new();

            foreach (KeyValuePair<Type, string> configResourcesPath in _configsResourcesPaths)
            {
                ScriptableObject config = _resources.Load<ScriptableObject>(configResourcesPath.Value);
                loadedConfigs.Add(configResourcesPath.Key, config);
                yield return null;
            }

            onConfigsLoaded?.Invoke(loadedConfigs);
        }
    }
}
