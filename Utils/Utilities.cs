using Comfort.Common;
using EFT;

namespace DebugTools.Utils;

internal static class Utilities
{
    public static GameWorld GameWorld => Singleton<GameWorld>.Instance;
    public static Player MainPlayer => GameWorld.MainPlayer;

    public static bool HiddenFromAI { get; set; }

    public static bool IsHiddenFromAI(IPlayer player)
    {
        return HiddenFromAI && player != null && player.IsYourPlayer;
    }
}
