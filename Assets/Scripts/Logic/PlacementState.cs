/// <summary>
/// High-level placement flow shared by placement, gesture, and UI scripts.
/// </summary>
public enum PlacementState
{
    Scanning,
    ReadyToPlace,
    Placed,
    Editing
}

public static class PlacementLogic
{
    public static string HintFor(PlacementState state)
    {
        switch (state)
        {
            case PlacementState.Scanning:
                return "Arahkan kamera ke lantai atau meja...";
            case PlacementState.ReadyToPlace:
                return "Tap pada grid untuk menaruh objek";
            case PlacementState.Placed:
                return "Tap objek untuk memilih";
            case PlacementState.Editing:
                return "Geser, putar, atau cubit untuk mengubah objek";
            default:
                return "Arahkan kamera ke lantai atau meja...";
        }
    }
}
