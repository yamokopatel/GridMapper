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
            maps![SelectedMap].SetBiomeId((byte)value!.Value);
            OnMapsChanged();
        }
    }
    partial void OnMapNameChanged(string value)
    {
        if(SelectedMap != -1 && !ChangingMap)
        {
            maps![SelectedMap].SetMapName(value);
            RenameItem(value);
            OnMapsChanged();
        }
    }
    #endregion
    
    #region FUNCTIONS
    private byte? NewMapId()
    {
        List<int> occupedIds = new List<int>();
        byte? freeId = null;
        for(int a = 0; a < maps!.Count; a++)
        {
            occupedIds.Add(maps[a].GetMapId());
        }
        for(int a = 0; a < 256; a++)
        {
            if (!occupedIds.Contains(a))
            {
                freeId = (byte)a;
                break;
            }
        }
        return freeId;
    }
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
        byte? newId = NewMapId();
        int newOffset = maps![^1].GetByteOffset() + 256;
        if(newId != null)
        {
            maps.Add(new Map(newId.Value, 0, newOffset, ""));
            OnMapCreated();
            MapsToItems();
            SelectedMap = maps!.Count - 1;
        }
        else
        {
            NoticeWindow notice = new NoticeWindow();
            NoticeWindowViewModel nwvm = new NoticeWindowViewModel("Can not create new map. Map limit is reached.");
            notice.DataContext = nwvm;
            notice.Show();
        }
    }
    [RelayCommand]
    private void DeleteMap()
    {
        // SelectedMap = BearerIn.DeleteMap();
        // MapsToItems();
    }
    #endregion
    
    #region EVENTS
    public event Action<int>? OtherMapSelected;
    public event Action? MapsChanged;
    public event Action? MapCreated;
    public event Action? MapDeleted;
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
    #endregion
}