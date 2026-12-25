namespace Downstream.Gear;

/// <summary>Climbing gear, and the markers that place it in rooms. The names are saved, so don't change them.</summary>
internal static class GearTypes
{
    public static AbstractPhysicalObject.AbstractObjectType TetherSpool = null!;
    public static AbstractPhysicalObject.AbstractObjectType SailSeed = null!;
    public static AbstractPhysicalObject.AbstractObjectType ClingResin = null!;
    public static AbstractPhysicalObject.AbstractObjectType DriftCell = null!;

    // Room settings use these to say where gear lies and where air rises.
    public static PlacedObject.Type PlacedTetherSpool = null!;
    public static PlacedObject.Type PlacedSailSeed = null!;
    public static PlacedObject.Type PlacedClingResin = null!;
    public static PlacedObject.Type PlacedDriftCell = null!;
    public static PlacedObject.Type Updraft = null!;

    public static void Register()
    {
        TetherSpool = new AbstractPhysicalObject.AbstractObjectType("DownstreamTetherSpool", true);
        SailSeed = new AbstractPhysicalObject.AbstractObjectType("DownstreamSailSeed", true);
        ClingResin = new AbstractPhysicalObject.AbstractObjectType("DownstreamClingResin", true);
        DriftCell = new AbstractPhysicalObject.AbstractObjectType("DownstreamDriftCell", true);
        PlacedTetherSpool = new PlacedObject.Type("DownstreamTetherSpool", true);
        PlacedSailSeed = new PlacedObject.Type("DownstreamSailSeed", true);
        PlacedClingResin = new PlacedObject.Type("DownstreamClingResin", true);
        PlacedDriftCell = new PlacedObject.Type("DownstreamDriftCell", true);
        Updraft = new PlacedObject.Type("DownstreamUpdraft", true);
    }
}
