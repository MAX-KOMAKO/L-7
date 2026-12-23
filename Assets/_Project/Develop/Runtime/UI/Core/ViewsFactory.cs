using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._Project.Develop.Runtime.UI.Core
{
    public class ViewsFactory
    {
        private const string L7MainMenuScreenPath = "UI/MainMenu/L7MainMenuView";
        private const string LevelSelectPath = "UI/LevelSelect/LevelSelectView";
        private const string L7GameplayHudPath = "UI/Gameplay/L7GameplayHUD";
        private const string GameplayResultPopupPath = "UI/Gameplay/GameplayResultPopup";
        private const string SettingsPopupPath = "UI/MainMenu/SettingsPopupView";
        private const string HowToPlayPopupPath = "UI/MainMenu/HowToPlayPopup";
        private const string PermanentUpgradesPopupPath = "UI/PermanentUpgradesPopup/PermanentUpgradesPopupView";
        private const string DiamondShopPopupPath = "UI/DiamondShopPopup/DiamondShopPopupView";
        private const string CurrencyViewPath = "UI/Wallet/CurrencyView";
        private const string MainMenuScreenPath = "UI/MainMenu/MainMenuScreenView";
        private const string TestPopupPath = "UI/TestPopup";
        private const string LevelTilePath = "UI/LevelsMenuPopup/LevelTile";
        private const string LevelsMenuPopupPath = "UI/LevelsMenuPopup/LevelsMenuPopup";

        private readonly ResourcesAssetsLoader _resourcesAssetsLoader;

        private readonly Dictionary<string, string> _viewIDToResourcesPath = new Dictionary<string, string>()
        {
            {ViewIDs.CurrencyView, CurrencyViewPath },
            {ViewIDs.MainMenuScreen, MainMenuScreenPath },
            {ViewIDs.L7MainMenuScreen, L7MainMenuScreenPath },
            {ViewIDs.LevelSelect, LevelSelectPath },
            {ViewIDs.L7GameplayHud, L7GameplayHudPath },
            {ViewIDs.GameplayResultPopup, GameplayResultPopupPath },
            {ViewIDs.TestPopup, TestPopupPath },
            {ViewIDs.SettingsPopup, SettingsPopupPath },
            {ViewIDs.HowToPlayPopup, HowToPlayPopupPath },
            {ViewIDs.PermanentUpgradesPopup, PermanentUpgradesPopupPath },
            {ViewIDs.DiamondShopPopup, DiamondShopPopupPath },
            {ViewIDs.LevelTile, LevelTilePath },
            {ViewIDs.LevelsMenuPopup, LevelsMenuPopupPath }
        };

        public ViewsFactory(ResourcesAssetsLoader resourcesAssetsLoader)
        {
            _resourcesAssetsLoader = resourcesAssetsLoader;
        }

        public TView Create<TView>(string viewID, Transform parent = null) where TView : MonoBehaviour, IView
        {
            if (_viewIDToResourcesPath.TryGetValue(viewID, out string resourcePath) == false)
                throw new ArgumentException($"You didn;t set reource path for {typeof(TView)}, searched id: {viewID}");

            GameObject prefab = _resourcesAssetsLoader.Load<GameObject>(resourcePath);
            GameObject instance = Object.Instantiate(prefab, parent);
            TView view = instance.GetComponent<TView>();

            if (view == null)
            {
                instance.SetActive(false);
                Object.Destroy(instance);

                throw new InvalidOperationException($"Not found {typeof(TView)} component on view instance");
            }

            return view;
        }

        public void Release<TView>(TView view) where TView : MonoBehaviour, IView
        {
            Object.Destroy(view.gameObject);
        }
    }
}
