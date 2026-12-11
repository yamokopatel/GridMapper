using System;
using System.Collections.Generic;
using Avalonia.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace GridMapper.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    #region FIELDS
    private DataBearer bearer;
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";
    #endregion
    
    #region CONSTRUCTOR
    public MainViewModel()
    {
        bearer = new DataBearer();

        #region Subscriptions
        bearer.FilesLoaded += (maps) =>
        {
            OnMapsLoaded(maps);
        };
        bearer.SelectedMapChanged += (mapIndex, offset, mapId) =>
        {
            OnSelectedMapChanged(mapIndex);
            OnRequestedRefillField(offset, mapId);
        };
        bearer.MapCreatedOrDeleted += () =>
        {
            OnMapCreatedOrDeleted();
        };
        bearer.StructuresLoaded += (structures) =>
        {
            OnStructuresGot(structures);
        };
        bearer.ObjectsLoaded += (objects) =>
        {
            OnObjectsGot(objects);
        };
        bearer.MapRenamed += () =>
        {
            OnMapRenamed();
        };
        bearer.SelectedCellAndObjectChanged += (cellIndex, objIndex) =>
        {
            OnSelectedCellAndObjectChanged(cellIndex, objIndex);
        };
        #endregion
    }
    #endregion

    #region SETTERS
    public void SetProcessingMap(int mapIndex)
    {
        bearer.SetProcessingMap(mapIndex);
    }
    public void SetProcessingCellAndObject(int cellIndex, byte[] objCords)
    {
        bearer.SetProcessingCellAndObject(cellIndex, objCords);
    }
    #region Paths
    public void SetMapMetaPath(string path)
    {
        bearer.SetMapMetaPath(path);
    }
    public void SetStructurePath(string path)
    {
        bearer.SetStructurePath(path);
    }
    public void SetCellMetaPath(string path)
    {
        bearer.SetCellMetaPath(path);
    }
    #endregion
    public void SetChanged(bool changed)
    {
        bearer.SetChanged(changed);
    }
    #endregion

    #region FUNCTIONS
    public void CreateMap()
    {
        bearer.CreateMap();
    }
    public void DeleteMap()
    {
        bearer.DeleteMap();
    }
    public void SetBiomeId(byte biomeId)
    {
        bearer.SetMapBiomeId(biomeId);
    }
    public void SetMapName(string name)
    {
        bearer.SetMapName(name);
    }
    #endregion

    #region EVENTS
    public event Action<List<Map>>? MapsLoaded;
    public event Action<int>? SelectedMapChanged;
    public event Action<bool>? DataChanged;
    public event Action? MapCreatedOrDeleted;
    public event Action<List<byte>>? StructuresGot;
    public event Action<List<BaseObject>>? ObjectsGot;
    public event Action? MapRenamed;
    public event Action<int, byte>? RequestedRefillField;
    public event Action<int, int>? SelectedCellAndObjectChanged;
    #endregion

    #region EVENT SENDERS
    protected virtual void OnMapsLoaded(List<Map> maps)
    {
        MapsLoaded?.Invoke(maps);
    }
    protected virtual void OnSelectedMapChanged(int selectedMap)
    {
        SelectedMapChanged?.Invoke(selectedMap);
    }
    protected virtual void OnDataChanged(bool changed)
    {
        DataChanged?.Invoke(changed);
    }
    protected virtual void OnMapCreatedOrDeleted()
    {
        MapCreatedOrDeleted?.Invoke();
    }
    protected virtual void OnStructuresGot(List<byte> structures)
    {
        StructuresGot?.Invoke(structures);
    }
    protected virtual void OnObjectsGot(List<BaseObject> objects)
    {
        ObjectsGot?.Invoke(objects);
    }
    protected virtual void OnMapRenamed()
    {
        MapRenamed?.Invoke();
    }
    protected virtual void OnRequestedRefillField(int offset, byte id)
    {
        RequestedRefillField?.Invoke(offset, id);
    }
    protected virtual void OnSelectedCellAndObjectChanged(int cellIndex, int objIndex)
    {
        SelectedCellAndObjectChanged?.Invoke(cellIndex, objIndex);
    }
    #endregion

    #region COMMANDS
    [RelayCommand]
    private void Save()
    {
        bearer.SaveData();
    }
    [RelayCommand]
    private void Undo()
    {
        bearer.AskLoadData();
    }
    #endregion
}
