using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace ReplicatorStock
{
    /// <summary>Shows how many of each ingredient you carry in the replicator's recipe diagram.</summary>
    [BepInPlugin(Guid, "Replicator Stock", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private const string Guid = "quvano.dsp.replicatorstock";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            new Harmony(Guid).PatchAll(typeof(Patches));
            Logger.LogInfo("Loaded.");
        }
    }
}
