namespace INDModule.Revit;

/// <summary>
///     Converts element identifiers between Revit and the Revit-independent layers.
/// </summary>
/// <remarks>Revit 2024 widened identifiers to 64 bits; earlier versions use 32-bit integers.</remarks>
internal static class ElementIdConversions
{
    public static long ToLongId(this ElementId id)
    {
#if REVIT2024_OR_GREATER
        return id.Value;
#else
        return id.IntegerValue;
#endif
    }

    public static ElementId ToRevitElementId(this long id)
    {
#if REVIT2024_OR_GREATER
        return new ElementId(id);
#else
        return new ElementId(checked((int)id));
#endif
    }
}
