using Robust.Shared.Prototypes;

namespace Content.Shared._Harmony.SpaceLaw;

[Prototype]
public sealed partial class SpaceLawGroupPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; }

    [DataField]
    public LocId Name { get; set; }

    [DataField]
    public Color Color { get; set; }

    /// <summary>
    /// Whether this will block lower severity crimes from being counted from the same group or not
    /// </summary>
    [DataField]
    public bool Blocking { get; set; }
}
