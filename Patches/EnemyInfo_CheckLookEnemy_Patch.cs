using System.Reflection;
using DebugTools.Utils;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

internal sealed class EnemyInfo_CheckLookEnemy_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(EnemyInfo)
            .GetMethod(nameof(EnemyInfo.CheckLookEnemy));
    }

    [PatchPrefix]
    public static bool Prefix(EnemyInfo __instance)
    {
        if (!Utilities.IsHiddenFromAI(__instance.Person))
        {
            return true;
        }

        // Lets a bot that was already looking at the player lose them the normal way
        if (__instance.IsVisible)
        {
            __instance.SetCanShoot(false);
            __instance.SetVisible(false);
            __instance.SetVisibleType(EEnemyPartVisibleType.NotVisible);
        }

        return false;
    }
}
