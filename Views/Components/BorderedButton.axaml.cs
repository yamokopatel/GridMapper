using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Interactivity;
using System;
using Avalonia.Platform;
using Avalonia.Media.Imaging;

namespace GridMapper.Views.Components;

public partial class BorderedButton : UserControl
{
    // private byte CellByte = 0;
    #region PROPERTIES
    #region Inputting
    public static readonly StyledProperty<int> CellIndexProperty = 
        AvaloniaProperty.Register<BorderedButton, int>(nameof(CellIndex));
    public int CellIndex
    {
        get => GetValue(CellIndexProperty);
        set => SetValue(CellIndexProperty, value);
    }
    public static readonly StyledProperty<byte> CellByteProperty =
        AvaloniaProperty.Register<BorderedButton, byte>(nameof(CellByte));
    public byte CellByte
    {
        get => GetValue(CellByteProperty);
        set => SetValue(CellByteProperty, value);
    }
    public static readonly StyledProperty<byte> XProperty =
        AvaloniaProperty.Register<BorderedButton, byte>(nameof(X));
    public byte X
    {
        get => GetValue(XProperty);
        set => SetValue(XProperty, value);
    }
    public static readonly StyledProperty<byte> ZProperty =
        AvaloniaProperty.Register<BorderedButton, byte>(nameof(Z));
    public byte Z
    {
        get => GetValue(ZProperty);
        set => SetValue(ZProperty, value);
    }
    public static readonly StyledProperty<string?> IconPathProperty =
        AvaloniaProperty.Register<BorderedButton, string?>(nameof(IconPath));
    public string? IconPath
    {
        get => GetValue(IconPathProperty);
        set => SetValue(IconPathProperty, value);
    }
    #endregion

    #region Outputting
    public static readonly StyledProperty<IBrush> LeftBorderBrushProperty =
        AvaloniaProperty.Register<BorderedButton, IBrush>(nameof(LeftBorderBrush));
    
    public IBrush LeftBorderBrush
    {
        get => GetValue(LeftBorderBrushProperty); 
        set => SetValue(LeftBorderBrushProperty, value); 
    }
    //  top border color
    public static readonly StyledProperty<IBrush> TopBorderBrushProperty = 
        AvaloniaProperty.Register<BorderedButton, IBrush>(nameof(TopBorderBrush));
    public IBrush TopBorderBrush
    { 
        get => GetValue(TopBorderBrushProperty); 
        set => SetValue(TopBorderBrushProperty, value); 
    }
    //  right border color
    public static readonly StyledProperty<IBrush> RightBorderBrushProperty =
        AvaloniaProperty.Register<BorderedButton, IBrush>(nameof(RightBorderBrush));
    public IBrush RightBorderBrush
    { 
        get => GetValue(RightBorderBrushProperty); 
        set => SetValue(RightBorderBrushProperty, value); 
    }
    //  bottom border color
    public static readonly StyledProperty<IBrush> BottomBorderBrushProperty =
        AvaloniaProperty.Register<BorderedButton, IBrush>(nameof(BottomBorderBrush));
    public IBrush BottomBorderBrush
    { 
        get => GetValue(BottomBorderBrushProperty); 
        set => SetValue(BottomBorderBrushProperty, value); 
    }
    //  button image
    public static readonly StyledProperty<IImage?> ButtonImageProperty = 
        AvaloniaProperty.Register<BorderedButton, IImage?>(nameof(ButtonImage));
    public IImage? ButtonImage
    {
        get => GetValue(ButtonImageProperty);
        set => SetValue(ButtonImageProperty, value);
    }
    #endregion
    #endregion

    #region   CONSTRUCTOR
    public BorderedButton()
    {
        InitializeComponent();
    }
    #endregion

    #region   FUNCTIONS
    private void SetBorderColors()
    {
        LeftBorderBrush = BorderColor((byte)((CellByte >> 6) & 0b11));
        TopBorderBrush = BorderColor((byte)((CellByte >> 4) & 0b11));
        RightBorderBrush = BorderColor((byte)((CellByte >> 2) & 0b11));
        BottomBorderBrush = BorderColor((byte)(CellByte & 0b11));
    }
    private IBrush BorderColor(byte value)
    {
        switch (value)
        {
            case 0: return Brushes.White;
            case 1: return Brushes.Brown;
            case 2: return Brushes.Cyan;
            case 3: return Brushes.Violet;
            default: return Brushes.White;
        }
    }
    #endregion

    #region  CLICK
    private void Cell_Select(object sender, RoutedEventArgs args)
    {
        OnChangedSelectedCell(CellIndex, X, Z);
    }
    #endregion

    #region  PROPERTY CHANGED
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if(change.Property == CellByteProperty)
        {
            SetBorderColors();
        }
        if(change.Property == IconPathProperty)
        {
            ButtonImage = (IconPath != null 
                ? new Bitmap(AssetLoader.Open(new Uri(IconPath))) 
                : null);
        }
    }
    #endregion

    #region EVENT
    public static readonly RoutedEvent<IndexedEventArgs<byte[]>> ChangedSelectedCellEvent =
        RoutedEvent.Register<BorderedButton, IndexedEventArgs<byte[]>>(
            nameof(ChangedSelectedCell),
            RoutingStrategies.Bubble
        );
    #endregion

    #region EVENT HANDLER
    public event EventHandler<IndexedEventArgs<byte[]>> ChangedSelectedCell
    {
        add => AddHandler(ChangedSelectedCellEvent, value);
        remove => RemoveHandler(ChangedSelectedCellEvent, value);
    }
    #endregion

    #region EVENT SENDER
    protected virtual void OnChangedSelectedCell(int cellIndex, byte x, byte z)
    {
        byte[] cords = {x, z}; 
        RaiseEvent(new IndexedEventArgs<byte[]>(ChangedSelectedCellEvent, cellIndex, cords));
    }
    #endregion
}