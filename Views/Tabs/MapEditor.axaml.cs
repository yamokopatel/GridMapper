using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GridMapper.ViewModels.Tabs;

namespace GridMapper.Views.Tabs;

public partial class MapEditor : UserControl
{
    #region FIELDS
    private MapEditorViewModel mevm;
    #endregion

    #region CONSTRUCTOR
    public MapEditor()
    {
        mevm = new MapEditorViewModel();
        DataContext = mevm;
        // Initialization
        InitializeComponent();
        #region Subscriptions
        #region native
        mevm.OtherMapSelected += (mapIndex) =>
        {
            OnSelectedMapChanged(mapIndex);
        };
        mevm.MapsChanged += () =>
        {
            OnMapListEdited();
        };
        mevm.MapCreated += () =>
        {
            OnMapCreated();
        };
        mevm.MapDeleted += () =>
        {
            OnMapDeleted();
        };
        mevm.BiomeIdChanged += (biomeId) =>
        {
            OnBiomeIdChanged(biomeId);
        };
        mevm.NameChanged += (name) =>
        {
            OnNameChanged(name);
        };
        #endregion

        #region avalonia
        this.AddHandler(MainWindow.MapListLoadedEvent, OnMapListLoaded);
        this.AddHandler(MainWindow.ProcessableMapChangedEvent, OnProcessableMapChanged);
        this.AddHandler(MainWindow.MapCreatedOrDeletedEvent, OnMapCreatedOrDeleted);
        #endregion
        #endregion
    }
    #endregion

    #region FUNCTIONS
    private void OnMapListLoaded(object? sender, ListEventAgrs<Map> args)
    {
        mevm.SetMapList(args.Values);
    }
    private void OnProcessableMapChanged(object? sender, NumberChangedEventArgs<int> args)
    {
        mevm.SetSelectedMap(args.Value);
    }
    private void OnMapCreatedOrDeleted(object? sender)
    {
        mevm.UpdateSelector();
    }
    #endregion
    
    #region EVENTS
    public static readonly RoutedEvent<NumberChangedEventArgs<int>> SelectedMapChangedEvent =
        RoutedEvent.Register<MapEditor, NumberChangedEventArgs<int>>(
            nameof(SelectedMapChanged),
            RoutingStrategies.Bubble
        );
    public static readonly RoutedEvent<RoutedEventArgs> MapListEditedEvent =
        RoutedEvent.Register<MapEditor, RoutedEventArgs>(
            nameof(MapListEdited),
            RoutingStrategies.Bubble
        );
    public static readonly RoutedEvent<RoutedEventArgs> MapCreatedEvent =
        RoutedEvent.Register<MapEditor, RoutedEventArgs>(
            nameof(MapCreated),
            RoutingStrategies.Bubble
        );
    public static readonly RoutedEvent<RoutedEventArgs> MapDeletedEvent =
        RoutedEvent.Register<MapEditor, RoutedEventArgs>(
            nameof(MapDeleted),
            RoutingStrategies.Bubble
        );
    public static readonly RoutedEvent<NumberChangedEventArgs<byte>> BiomeIdChangedEvent =
        RoutedEvent.Register<MapEditor, NumberChangedEventArgs<byte>>(
            nameof(BiomeIdChanged),
            RoutingStrategies.Bubble
        );
    public static readonly RoutedEvent<StringChangedEventArgs> NameChangedEvent =
        RoutedEvent.Register<MapEditor, StringChangedEventArgs>(
            nameof(NameChanged),
            RoutingStrategies.Bubble
        );
    #endregion

    #region EVENT HANDLERS
    public event EventHandler<NumberChangedEventArgs<int>> SelectedMapChanged
    {
        add => AddHandler(SelectedMapChangedEvent, value);
        remove => RemoveHandler(SelectedMapChangedEvent, value);
    }
    public event EventHandler<RoutedEventArgs> MapListEdited
    {
        add => AddHandler(MapListEditedEvent, value);
        remove => RemoveHandler(MapListEditedEvent, value);
    }
    public event EventHandler<RoutedEventArgs> MapCreated
    {
        add => AddHandler(MapCreatedEvent, value);
        remove => RemoveHandler(MapCreatedEvent, value);
    }
    public event EventHandler<RoutedEventArgs> MapDeleted
    {
        add => AddHandler(MapDeletedEvent, value);
        remove => RemoveHandler(MapDeletedEvent, value);
    }
    public event EventHandler<NumberChangedEventArgs<byte>> BiomeIdChanged
    {
        add => AddHandler(BiomeIdChangedEvent, value);
        remove => RemoveHandler(BiomeIdChangedEvent, value);
    }
    public event EventHandler<StringChangedEventArgs> NameChanged
    {
        add => AddHandler(NameChangedEvent, value);
        remove => RemoveHandler(NameChangedEvent, value);
    }
    #endregion

    #region EVENT SENDERS
    protected virtual void OnSelectedMapChanged(int mapIndex)
    {
        RaiseEvent(new NumberChangedEventArgs<int>(SelectedMapChangedEvent, mapIndex));
    }
    protected virtual void OnMapListEdited()
    {
        RaiseEvent(new RoutedEventArgs(MapListEditedEvent));
    }
    protected virtual void OnMapCreated()
    {
        RaiseEvent(new RoutedEventArgs(MapCreatedEvent));
    }
    protected virtual void OnMapDeleted()
    {
        RaiseEvent(new RoutedEventArgs(MapDeletedEvent));
    }
    protected virtual void OnBiomeIdChanged(byte biomeId)
    {
        RaiseEvent(new NumberChangedEventArgs<byte>(BiomeIdChangedEvent, biomeId));
    }
    protected virtual void OnNameChanged(string name)
    {
        RaiseEvent(new StringChangedEventArgs(NameChangedEvent, name));
    }
    #endregion
}