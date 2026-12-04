using System.ComponentModel.DataAnnotations;
using System.Net;
using Content.Shared._Harmony.SpaceLaw;
using Content.Shared.Security.Components;
using JetBrains.Annotations;
using Robust.Shared.Configuration;
using Robust.Shared.Prototypes;

namespace Content.Client.Security.Ui;

[UsedImplicitly]
public sealed partial class GenpopLockerBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    [Dependency] private IPrototypeManager _prototypeManager = null!;

    private GenpopLockerMenu? _menu;

    protected override void Open()
    {
        base.Open();

        _menu = new (Owner, EntMan);

        _menu.OnConfigurationComplete += (name, time, crime) =>
        {
            SendPredictedMessage(new GenpopLockerIdConfiguredMessage(name, time, crime));
            Close();
        };

        _menu.OnClose += Close;
        _menu.OpenCentered();
        Reset();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing)
            return;
        _menu?.Orphan();
        _menu = null;
    }

    private void Reset()
    {
        List<ProtoId<SpaceLawPrototype>> spaceLaws = new();

        foreach (var spaceLaw in _prototypeManager.EnumeratePrototypes<SpaceLawPrototype>())
        {
            spaceLaws.Add(spaceLaw.ID);
        }

        spaceLaws.Sort();
        _menu?.Reset(spaceLaws, _prototypeManager);
    }
}

