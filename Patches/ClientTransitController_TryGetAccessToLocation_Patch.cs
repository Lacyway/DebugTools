using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

/// <summary>
/// Some transits are hidden while their access item is missing
/// </summary>
internal sealed class ClientTransitController_TryGetAccessToLocation_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ClientTransitController)
            .GetMethod(nameof(ClientTransitController.TryGetAccessToLocation));
    }

    [PatchPrefix]
    public static bool Prefix(ref string keyId, ref bool __result)
    {
        if (!DT_Plugin.UnlockMaps.Value)
        {
            return true;
        }

        keyId = string.Empty;
        __result = true;
        return false;
    }
}
