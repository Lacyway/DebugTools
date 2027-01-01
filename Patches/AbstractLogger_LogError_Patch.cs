using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

/// <summary>
/// The game logs bots that fail to activate on its own, but only to its aiErrors log
/// </summary>
internal sealed class AbstractLogger_LogError_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(AbstractLogger)
            .GetMethod(nameof(AbstractLogger.LogError), [typeof(string), typeof(Il2CppReferenceArray<Il2CppSystem.Object>)]);
    }

    [PatchPrefix]
    public static void Prefix(string format, Il2CppReferenceArray<Il2CppSystem.Object> args)
    {
        if (DT_Plugin.CatchBotErrors.Value && format.StartsWith("Bot activate FAIL"))
        {
            Logger.LogError($"[BotActivation Exception]: {Il2CppSystem.String.Format(format, args)}");
        }
    }
}
