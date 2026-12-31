using System.Reflection;
using DebugTools.Utils;
using EFT;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

internal sealed class BotHearingSensor_OnSoundPlayedInner_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(BotHearingSensor)
            .GetMethod(nameof(BotHearingSensor.OnSoundPlayedInner));
    }

    [PatchPrefix]
    public static bool Prefix(IPlayer player)
    {
        return !Utilities.IsHiddenFromAI(player);
    }
}
