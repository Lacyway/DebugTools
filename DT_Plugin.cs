using System;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Configuration;
using Comfort.Common;
using DebugTools.Patches;
using DebugTools.Utils;
using EFT;
using EFT.InputSystem;
using EFT.UI;
using SPTushonka.Reflection.Commands;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace DebugTools;

[BepInPlugin("lcw.lacyway.dt", "DebugTools", PluginVersion)]
[BepInDependency("com.sptushonka.core")]
[BepInIncompatibility("com.fika.core")] // free cam collides
internal sealed class DT_Plugin : BasePlugin
{
    public const string PluginVersion = "2.0.0";

    public static ConfigEntry<bool> AZERTYMode { get; set; }
    public static ConfigEntry<bool> ShowOverlay { get; set; }
    public static ConfigEntry<bool> DroneMode { get; set; }
    public static ConfigEntry<KeyboardShortcut> FreeCamButton { get; set; }
    public static ConfigEntry<KeyboardShortcut> GiveItemUIButton { get; set; }
    public static ConfigEntry<KeyboardShortcut> DebugMenuButton { get; set; }
    public static ConfigEntry<bool> CatchBotErrors { get; set; }
    public static ConfigEntry<bool> UnlockMaps { get; set; }

    public static InputTree InputTree
    {
        get
        {
            if (_inputTree == null)
            {
                var inputObj = GameObject.Find("___Input")
                    ?? throw new NullReferenceException("Could not find InputTree object!");

                _inputTree = inputObj.GetComponent<InputTree>();
            }

            return _inputTree;
        }
    }

    // Unused flag, so that closing a menu doesn't affect the other users of UIEventSystem
    public const UIEventSystem.EInputEnabler InputEnabler = (UIEventSystem.EInputEnabler)4;

    private static InputTree _inputTree;

    internal static DT_Plugin Instance { get; private set; }
    internal static ManualLogSource DT_Logger;
    internal static InternalBundleLoader BundleLoader { get; private set; }

    internal ItemUIService ItemUIService { get; private set; }

    private GiveItemUI _giveItemUI;
    private DebugMenu _debugMenu;
    private bool _itemsReady;

    public override void Load()
    {
        Instance = this;

        DT_Logger = Log;
        DT_Logger.LogInfo($"{nameof(DT_Plugin)} has been loaded.");

        AZERTYMode = Config.Bind("Free camera", "AZERTY Mode",
            false, new ConfigDescription("If AZERTY mode should be used for controls in free cam."));
        ShowOverlay = Config.Bind("Free camera", "Show Overlay",
            true, new ConfigDescription("If the keybind overlay should be shown in free cam."));
        DroneMode = Config.Bind("Free camera", "Drone Mode",
            false, new ConfigDescription("If drone mode controls should be enabled in free cam."));

        FreeCamButton = Config.Bind("Key Binds", "Free Cam Button",
            new KeyboardShortcut(KeyCode.F9), new ConfigDescription("The key used to toggle free cam in raid."));
        GiveItemUIButton = Config.Bind("Key Binds", "Item Database Button",
            new KeyboardShortcut(KeyCode.F10), new ConfigDescription("The key used to toggle the item database.\nWill not work until the database and locales are loaded."));
        DebugMenuButton = Config.Bind("Key Binds", "Debug Menu Button",
            new KeyboardShortcut(KeyCode.F11), new ConfigDescription("The key used to toggle the debug menu.\nOnly works in raids."));

        CatchBotErrors = Config.Bind("Bots", "Catch Bot Errors",
            false, new ConfigDescription("If bot activation errors should be caught and logged during initialization."));

        UnlockMaps = Config.Bind("World", "Unlock Maps And Transits",
            false, new ConfigDescription("If all maps and transits should be unlocked, ignoring their quests and access items.\nDoes not change the profile. Restart the game after turning it off."));

        Il2CppInjection.RegisterAll(typeof(DT_Plugin).Assembly, Log);

        new PlayerOwner_Run_Patch().Enable();
        new LocalGame_Stop_Patch().Enable();
        new LabsKeycardDebugPatch().Enable();
        new MatchMakerSelectionLocationScreen_Show_Patch().Enable();
        new AbstractLogger_LogError_Patch().Enable();
        new EnemyInfo_CheckLookEnemy_Patch().Enable();
        new EnemyInfo_SetVisible_Patch().Enable();
        new BotHearingSensor_OnSoundPlayedInner_Patch().Enable();
        new BotsGroup_ReportAboutEnemy_Patch().Enable();
        new ClientTransitController_TryGetAccessToLocation_Patch().Enable();
        new TransitCompletedQuestRequirement_Met_Patch().Enable();
        new TransitController_TryInitRequirementReferences_Patch().Enable();

        ConsoleCommandRegistry.RegisterCommandGroup<DebugCommands>();

        BundleLoader = new InternalBundleLoader();

        AddComponent<DT_Component>();

        _ = CreateItemUIService();
    }

    public void CreateGiveItemUI()
    {
        if (!_itemsReady)
        {
            DT_Logger.LogWarning("Item service not ready");
            return;
        }

        var giveItemUI = BundleLoader.GetGiveItemUI();
        var newUI = GameObject.Instantiate(giveItemUI);
        GameObject.DontDestroyOnLoad(newUI);
        _giveItemUI = newUI.AddComponent<GiveItemUI>();
    }

    public void CreateDebugMenu()
    {
        if (!_itemsReady)
        {
            DT_Logger.LogWarning("Item service not ready");
            return;
        }

        var debugTemplate = BundleLoader.GetDebugMenu();
        var copy = GameObject.Instantiate(debugTemplate);
        GameObject.DontDestroyOnLoad(copy);
        copy.name = "DebugMenu";
        _debugMenu = copy.AddComponent<DebugMenu>();
    }

    internal void Update()
    {
        if (GiveItemUIButton.Value.IsDown())
        {
            if (_giveItemUI == null)
            {
                CreateGiveItemUI();
            }

            if (_giveItemUI != null)
            {
                _giveItemUI.Toggle();
            }
        }

        if (DebugMenuButton.Value.IsDown())
        {
            if (_debugMenu == null)
            {
                CreateDebugMenu();
            }

            if (_debugMenu != null)
            {
                _debugMenu.Toggle();
            }
        }
    }

    public async Task CreateItemUIService()
    {
        ItemUIService = new ItemUIService();
        while (!Singleton<ItemFactory>.Instantiated || Singleton<ItemFactory>.Instance._itemPresets == null)
        {
            await Task.Delay(TimeSpan.FromSeconds(1d));
        }

        DT_Logger.LogInfo("ItemFactory ready, caching items");
        try
        {
            await ItemUIService.Init();
            _itemsReady = true;
        }
        catch (Exception ex)
        {
            DT_Logger.LogError(ex);
            throw;
        }
    }
}
