using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    [ModInitializer(nameof(Initialize))]
    public class MainFile
    {
        public const string ModId = "SlayTheSpire2Mod";
        public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

        public static void Initialize()
        {
            Harmony harmony = new(ModId);
            harmony.PatchAll();
            PvPNetworkManager.Initialize();

            Logger.Info("PvP Mod Initialized successfully without Godot Node hooks.");
        }
    }
}