using System.Reflection;
using DebugTools.Utils;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

/// <summary>
/// Some bosses and events mark the player as visible without looking
/// </summary>
internal sealed class EnemyInfo_SetVisible_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EnemyInfo)
            .GetMethod(nameof(EnemyInfo.SetVisible));
    }

    [PatchPrefix]
    public static void Prefix(EnemyInfo __instance, ref bool value)
    {
        if (value && Utilities.IsHiddenFromAI(__instance.Person))
        {
            value = false;
        }
    }
}
