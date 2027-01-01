using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

/// <summary>
/// Skips the quest, item, time and party requirements of the transit to Terminal
/// </summary>
internal sealed class TransitController_TryInitRequirementReferences_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TransitController)
            .GetMethod(nameof(TransitController.TryInitRequirementReferences));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return !DT_Plugin.UnlockMaps.Value;
    }
}
