using System.Linq;

namespace Downstream.Creatures;

/// <summary>
/// Lets Miros birds into the halls under the Middens. With Remix or The Watcher, the game goes by what each region's properties file says about its rooms.
/// Without them it only knows a list of its own rooms, so ours are added to it.
/// </summary>
internal static class MirosTunnels
{
    private static readonly string[] Rooms = { "DMID_G01", "DMID_G02" };

    public static void Apply() => MirosBirdAbstractAI.UGLYHARDCODEDALLOWEDROOMS = MirosBirdAbstractAI.UGLYHARDCODEDALLOWEDROOMS.Union(Rooms).ToArray();
}
