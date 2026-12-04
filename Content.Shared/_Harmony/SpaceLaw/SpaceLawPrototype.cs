using Content.Shared.Database;
using Content.Shared.Tools.Components;
using Robust.Shared.Prototypes;

namespace Content.Shared._Harmony.SpaceLaw;

[Prototype]
public sealed partial class SpaceLawPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; }

    // I don't like this. Someone will probably ask this to be changed, I don't doubt it, but for now this is OK
    [DataField]
    public LocId Name { get; private set; }

    [DataField]
    public LocId Desc { get; private set; }

    [DataField]
    public LocId Note { get; private set; }

    [DataField]
    public ProtoId<SpaceLawGroupPrototype>? Group { get; set; }

    /// <summary>
    /// What row this law should appear on, There's no 'max' row as it grabs the num of rows to generate from the highest
    /// TODO: Integration test/basic code that checks/removes empty rows
    /// </summary>
    [DataField(required: true)]
    public int Row { get; set; }

    [DataField(required: true)]
    public LawSeverity Severity { get; set; }

    /// <remarks>
    /// Used for problematic Laws that should rarely if ever should see the light of day.
    /// Ex: Refusal of Mind Shielding & Possession: Terrorism respectively
    /// Former from the lack of Revolutions and rarity of BB deconversions.
    /// The latter being extrapolated when Mass Destruction or Possession: Weaponry is more applicable.
    /// </remarks>
    [DataField]
    public LogImpact Impact = LogImpact.Low;

    public enum LawSeverity : byte
    {
        Minor = 1,
        Moderate,
        Major,
        Extreme,
        Capital,
    }
}
