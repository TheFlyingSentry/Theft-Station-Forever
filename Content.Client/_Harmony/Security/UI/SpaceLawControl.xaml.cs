using System.Linq;
using System.Numerics;
using Content.Shared._Harmony.SpaceLaw;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Client.UserInterface.XAML;
using Robust.Shared.Prototypes;

namespace Content.Client._Harmony.Security.UI;

public sealed partial class SpaceLawControl : GridContainer
{
    [Dependency] private IResourceCache _cache = default!;

    private readonly Dictionary<ProtoId<SpaceLawPrototype>, ContainerButton> _buttonList = new();

    public SpaceLawControl()
    {
        RobustXamlLoader.Load(this);
        IoCManager.InjectDependencies(this);

        //_sawmill = _logManager.GetSawmill("accesslevelcontrol");
    }

    internal void Populate(List<ProtoId<SpaceLawPrototype>> spaceLaws, IPrototypeManager protoManager)
    {
        var spaceLaw = new List<SpaceLawPrototype>();

        foreach (var law in spaceLaws)
        {
            if (protoManager.TryIndex(law, out var proto))
            {
                spaceLaw.Add(proto);
            }
        }

        var spaceLawRows = new List<int>();

        for (var i = 0; i < spaceLaw.Count(); i++)
        {
            var law = spaceLaw.ElementAt(i);

            if(!spaceLawRows.Contains(law.Row))
                spaceLawRows.Add(law.Row);
        }

        var numColumns = 5; // TODO: CVAR

        var cells = new List<SpaceLawPrototype?>();

        for (var i = 0; i < spaceLawRows.Count * numColumns; i++)
        {
            cells.Add(null);
        }

        foreach (var law in spaceLaw)
        {
            var actualRow = spaceLawRows.Contains(law.Row)
                ? spaceLawRows.FindAll(row => row < law.Row).Count
                : law.Row;

            var meow = (int)law.Severity + actualRow * numColumns - 1;

            cells[meow] = law;
        }

        foreach (var spaceLawButton in cells)
        {
            var button = CreateSpaceLawButton(spaceLawButton, protoManager);
            if(spaceLawButton != null)
                _buttonList.Add(spaceLawButton, button);
            AddChild(button);
        }
    }

    private ContainerButton CreateSpaceLawButton(SpaceLawPrototype? spaceLaw, IPrototypeManager protoManager)
    {
        var smallFont = new VectorFont(_cache.GetResource<FontResource>("/Fonts/NotoSans/NotoSans-Regular.ttf"), 10);

        var minsize = Vector2.Create(135, 100);

        if (spaceLaw != null) // PR note: I really don't like how this is done admittedly so if there's a better way do tell
        {

            var spaceGroupColor = spaceLaw.Group != null
                ? protoManager.Index(spaceLaw.Group).Color
                : Color.FromHex("#3a3a3a");

            var button = new ContainerButton
            {
                Name = spaceLaw.ID,
                Access = AccessLevel.Public,
                ToggleMode = true,
                MinSize = minsize,
                HorizontalAlignment = HAlignment.Center,
                Margin = new Thickness(1),
                ToolTip = Loc.GetString(spaceLaw.Desc)
            };

            var spaceLawCode = spaceLaw.Row < 10
                ? "space-law-zero-notation"
                : "space-law-base-notation";


            button.AddChild(new PanelContainer
            {
                HorizontalExpand = true,
                VerticalExpand = true,
                MaxSize = minsize,
                PanelOverride = new StyleBoxFlat
                {
                    BorderColor = spaceGroupColor,
                    BorderThickness = new Thickness(4),
                    BackgroundColor = Color.FromHex("#1A1B24"),
                },
                Children =
                {
                    new RichTextLabel
                    {
                        Text = Loc.GetString(spaceLaw.Name),
                        VerticalAlignment = VAlignment.Top,
                        HorizontalAlignment = HAlignment.Left,
                        Margin = new Thickness(5)
                    },

                    new Label
                    {
                        Text = Loc.GetString(spaceLawCode,
                            ("severity", (int)spaceLaw.Severity),
                            ("row", spaceLaw.Row.ToString())),
                        HorizontalAlignment = HAlignment.Right,
                        VerticalAlignment = VAlignment.Bottom,
                        FontColorOverride = Color.Gray,
                        FontOverride = smallFont,
                        Margin = new Thickness(0, 0 ,1 ,0),
                    }
                }
            });

            return button;
        }

        var fakeButton = new ContainerButton
        {
            Disabled = true,
            MinSize = minsize,
            HorizontalAlignment = HAlignment.Center,
            Margin = new Thickness(1),
        };

        fakeButton.AddChild(new PanelContainer
        {
            HorizontalExpand = true,
            VerticalExpand = true,
            MaxSize = minsize,
            PanelOverride = new StyleBoxFlat
            {
                BackgroundColor = Color.FromHex("#1A1B24"),
            },
        });

        return fakeButton;
    }
}
