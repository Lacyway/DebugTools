using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

internal class LabsKeycardDebugPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(MatchmakerOperation)
            .GetMethod(nameof(MatchmakerOperation.TryGetAccessToLocation));
    }

    [PatchPrefix]
    public static bool Prefix(ref string keyId, ref bool __result)
    {
        keyId = string.Empty;
        __result = true;
        return false;
    }
}
