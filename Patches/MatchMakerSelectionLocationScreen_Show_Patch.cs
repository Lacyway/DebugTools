using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.UI.Matchmaker;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace DebugTools.Patches;

internal sealed class MatchMakerSelectionLocationScreen_Show_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchMakerSelectionLocationScreen), nameof(MatchMakerSelectionLocationScreen.Show),
            [typeof(IEftSession), typeof(RaidSettings), typeof(MatchmakerPlayersController)]);
    }

    [PatchPrefix]
    public static void Prefix()
    {
        Singleton<GlobalConfiguration>.Instance.TimeBeforeDeployLocal = 3;
    }
}
