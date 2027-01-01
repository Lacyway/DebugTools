using System.Reflection;
using EFT.Interactive;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

/// <summary>
/// Transits that need a finished quest, such as the ones to Icebreaker
/// </summary>
internal sealed class TransitCompletedQuestRequirement_Met_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TransitCompletedQuestRequirement)
            .GetMethod(nameof(TransitCompletedQuestRequirement.Met));
    }

    [PatchPostfix]
    public static void Postfix(ref bool __result)
    {
        __result |= DT_Plugin.UnlockMaps.Value;
    }
}
