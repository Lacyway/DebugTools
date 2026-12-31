using System.Reflection;
using DebugTools.Utils;
using EFT;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

internal sealed class BotsGroup_ReportAboutEnemy_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // Only misses the report after killing a soldier on Terminal
#pragma warning disable SPT0002
        return typeof(BotsGroup)
            .GetMethod(nameof(BotsGroup.ReportAboutEnemy));
#pragma warning restore SPT0002
    }

    [PatchPrefix]
    public static bool Prefix(IPlayer enemy)
    {
        return !Utilities.IsHiddenFromAI(enemy);
    }
}
