using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using GridMapper.ViewModels.Components;

namespace GridMapper.Views.Components;

public partial class ButtonField : UserControl
{
    #region FIELDS
    private byte mapId;
    private int byteOffset;
    private List<byte> structures = new List<byte>();
    private List<BaseObject> objects = new List<BaseObject>();
    // TODO - add list loading
    #endregion

    #region PROPERTIES
    public static readonly StyledProperty<ObservableCollection<BorderedButton>> ButtonListProperty =
        AvaloniaProperty.Register<ButtonField, ObservableCollection<BorderedButton>>(nameof(ButtonList));
    public ObservableCollection<BorderedButton> ButtonList
    {
        get => GetValue(ButtonListProperty);
        set => SetValue(ButtonListProperty, value);
    }
    #endregion

    #region CONSTRUCTOR
    public ButtonField()
    {
        ButtonList = new ObservableCollection<BorderedButton>();
        InitializeComponent();

        #region Subscriptions
        this.AddHandler(MainWindow.RequestRefillFieldEvent, OnSelectedMapChanged);
        #endregion
    }
    #endregion

    #region FUNCTIONS
    private void RefillField()
    {
        ObservableCollection<BorderedButton> buttons = new ObservableCollection<BorderedButton>();
        for(int z = 0; z < 16; z++)
        {
            for(int x = 0; x < 16; x++)
            {
                int index = (byteOffset + z*16 + x);
                BorderedButton button = new BorderedButton
                {
                    CellIndex = index,
                    X = (byte)x,
                    Z = (byte)z,
                    CellByte = structures[index],
                    IconPath = setIconPath(objects.Find(o => o.GetMapId() == mapId && o.GetX() == x && o.GetZ() == z))
                };
                Grid.SetColumn(button,x);
                Grid.SetRow(button, z);
                buttons.Add(button);
            }
        }
        ButtonList = buttons;
    }
    private string? setIconPath(BaseObject? mapObject)
    {
        if(mapObject is Chest)
        {
            return "/Assets/Chest.png";
        }
        if(mapObject is Group)
        {
            return "/Assets/Group.png";
        }
        if(mapObject is Transition)
        {
            return "/Assets/Transition.png";
        }
        return null;
    }
    #endregion

    #region REACTIONS
    private void OnSelectedMapChanged(object? sender, IndexedEventArgs<byte> args)
    {
        mapId = args.Value;
        byteOffset = args.Index;
        RefillField();
    }
    #endregion
}