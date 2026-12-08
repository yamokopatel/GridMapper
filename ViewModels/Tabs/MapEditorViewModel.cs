using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GridMapper.ViewModels.Components;
using GridMapper.Views.Components;

namespace GridMapper.ViewModels.Tabs;

public partial class MapEditorViewModel : ViewModelBase
{
    public  MapEditorViewModel(){}

    #region  FIELDS
    private bool ChangingMap = false;
    private bool ParentMapChanging = false;
    private List<Map>? maps;

    //  PROPERTIES
    [ObservableProperty]
    public partial ObservableCollection<ComboBoxItem> MapOptions { get; set; } = new ObservableCollection<ComboBoxItem>();
    [ObservableProperty]
    public partial int SelectedMap { get; set; } = -1;
    [ObservableProperty]
    public partial bool SettingsVisible { get; set; } = false;
    [ObservableProperty]
    public partial bool AbleToDelete { get; set; } = false;
    [ObservableProperty]
    public partial byte? MapID { get; set; } = null;
    [ObservableProperty]
    public partial decimal? MapBiomeID { get; set; } = null;
    [ObservableProperty]
    public partial string MapName { get; set; } = "";
    // [ObservableProperty]
    // public partial string DebugText { get; set; } = ""; // Extra field to see this view errors
    #endregion

    #region SETTERS
    public void SetSelectedMap(int index)
    {
        if(SelectedMap != index)
        {
            ParentMapChanging = true;
            SelectedMap = index;
            ParentMapChanging = false;
        }
    }
    public void SetMapList(List<Map> maps)
    {
        this.maps = maps;
        MapsToItems();
    }
    public void UpdateSelector()
    {
        MapsToItems();
    }
    #endregion

    #region FIELD EVENTS
    partial void OnSelectedMapChanged(int value)
    {
        ChangingMap = true;
        if(!ParentMapChanging){
            OnOtherMapSelected(value);
        }
        AbleToDelete = value > -1;
        MapID = (value > -1) ? maps![value].GetMapId() : null;
        MapBiomeID = (value > -1) ? maps![value].GetBiomeId() : null;
        MapName = (value > -1) ? maps![value].GetMapName() : "";
        ChangingMap = false;
    }
    partial void OnMapBiomeIDChanged(decimal? value)
    {
        if(SelectedMap != -1 && !ChangingMap)
        {
            OnBiomeIdChanged((byte)value!.Value);
        }
    }
    partial void OnMapNameChanged(string value)
    {
        if(SelectedMap != -1 && !ChangingMap)
        {
            OnNameChanged(value);
            RenameItem(value);
        }
    }
    #endregion
    
    #region FUNCTIONS
    private void MapsToItems()
    {
        MapOptions.Clear();
        for(int a = 0; a < maps!.Count; a++)
        {
            ComboBoxItem item = new ComboBoxItem();
            item.Content = $"{maps![a].GetMapName()}\t({maps![a].GetMapId()})";
            MapOptions.Add(item);
        }
    }
    private void RenameItem(string name)
    {
        ComboBoxItem item = MapOptions[SelectedMap];
        string[] parts = item.Content!.ToString()!.Split("\t");
        parts[0] = name;
        string newName = $"{parts[0]}\t{parts[1]}";
        item.Content = newName;
    }
    #endregion
    
    #region COMMANDS
    [RelayCommand]
    private void NewMap()
    {
        OnMapCreated();
    }
    [RelayCommand]
    private void DeleteMap()
    {
        OnMapDeleted();
    }
    #endregion
    
    #region EVENTS
    public event Action<int>? OtherMapSelected;
    public event Action? MapsChanged;
    public event Action? MapCreated;
    public event Action? MapDeleted;
    public event Action<byte>? BiomeIdChanged;
    public event Action<string>? NameChanged;
    #endregion
    
    #region EVENT SENDERS
    protected virtual void OnOtherMapSelected(int mapIndex)
    {
        OtherMapSelected?.Invoke(mapIndex);
    }
    protected virtual void OnMapsChanged()
    {
        MapsChanged?.Invoke();
    }
    protected virtual void OnMapCreated()
    {
        MapCreated?.Invoke();
    }
    protected virtual void OnMapDeleted()
    {
        MapDeleted?.Invoke();
    }
    protected virtual void OnBiomeIdChanged(byte biomeId)
    {
        BiomeIdChanged?.Invoke(biomeId);
    }
    protected virtual void OnNameChanged(string name)
    {
        NameChanged?.Invoke(name);
    }
    #endregion
}