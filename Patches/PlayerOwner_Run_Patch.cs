using System.Reflection;
using Comfort.Common;
using DebugTools.FreeCamera;
using EFT;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

internal sealed class PlayerOwner_Run_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PlayerOwner)
            .GetMethod(nameof(PlayerOwner.Run));
    }

    [PatchPrefix]
    public static void Prefix()
    {
        if (Singleton<GameWorld>.Instance is not HideoutGameWorld)
        {
            Singleton<GameWorld>.Instance.gameObject.AddComponent<FreeCameraController>();
        }
    }
}
