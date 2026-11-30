using Robust.Shared.Prototypes;

namespace Content.Shared._Harmony.SpaceLaw;

[Prototype]
public sealed partial class SpaceLawGroupPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; }

    [DataField]
    public Color Color { get; set; }

    /// <summary>
    /// List of Laws that block each other
    /// Ex: Murder and Mass Murder Charges
    /// </summary>
    [DataField(required: true)]
    public HashSet<ProtoId<SpaceLawPrototype>> Tags;
}
