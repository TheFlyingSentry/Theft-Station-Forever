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
    private GenpopLockerMenu? _menu;

    protected override void Open()
    {
        base.Open();

        var dependencies = IoCManager.Instance!;
        _menu = new(Owner, EntMan, dependencies.Resolve<IPrototypeManager>());

        _menu.OnConfigurationComplete += (name, time, crime) =>
        {
            SendPredictedMessage(new GenpopLockerIdConfiguredMessage(name, time, crime));
            Close();
        };

        _menu.OnClose += Close;
        _menu.OpenCentered();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing)
            return;
        _menu?.Orphan();
        _menu = null;
    }
}

