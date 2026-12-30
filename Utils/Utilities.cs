using Comfort.Common;
using EFT;

namespace DebugTools.Utils;

internal static class Utilities
{
    public static GameWorld GameWorld => Singleton<GameWorld>.Instance;
    public static Player MainPlayer => GameWorld.MainPlayer;
}
