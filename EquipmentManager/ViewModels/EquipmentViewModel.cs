using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using EquipmentManager.View.Commands;
using EquipmentManager.View.Enums;
using System.Collections.ObjectModel;

namespace EquipmentManager.View.ViewModels;

public class EquipmentViewModel : ViewModelBase
{
    private ObservableCollection<Equipment> _equipments = [];
    public ObservableCollection<Equipment> Equipments
    {
        get => _equipments;
        set { _equipments = value; OnPropertyChanged(); }
    }

    private Equipment? _selectedEquipment;
    public Equipment? SelectedEquipment
    {
        get => _selectedEquipment;
        set 
        { 
            _selectedEquipment = value;
            IsSelectedEquipmentHasValue = SelectedEquipment != null;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsSelectedEquipmentHasValue));
        }
    }

    private bool _isSelectedEquipmentHasValue;
    public bool IsSelectedEquipmentHasValue
    {
        get => _isSelectedEquipmentHasValue;
        set { _isSelectedEquipmentHasValue = value; OnPropertyChanged(); }
    }

    private object? _currentEquipmentView;
    public object? CurrentEquipmentView
    {
        get => _currentEquipmentView;
        set { _currentEquipmentView = value; OnPropertyChanged(); }
    }

    private AddEquipmentViewModel _addEquipmentVm;
    public AddEquipmentViewModel AddEquipmentVM
    {
        get => _addEquipmentVm;
        set { _addEquipmentVm = value; OnPropertyChanged(); }
    }

    private UpdateEquipmentViewModel _updateEquipmentVm;
    public UpdateEquipmentViewModel UpdateEquipmentVM
    {
        get => _updateEquipmentVm;
        set { _updateEquipmentVm = value; OnPropertyChanged(); }
    }

    public RelayCommand RefreshEquipmentsCommand { get; set; }
    public RelayCommand ShowAllEquipmentCommnad { get; set; }
    public RelayCommand ShowAddEquipmentCommand { get; set; }
    public RelayCommand ShowUpdateEquipmentCommand { get; set; }
    public RelayCommand RemoveEquipmentCommand { get; set; }

    private readonly IEquipmentRepository _repository;

    public EquipmentViewModel(IEquipmentRepository repository)
    {
        _repository = repository;
        RefreshEquipments();

        AddEquipmentVM = new AddEquipmentViewModel(_repository);
        UpdateEquipmentVM = new UpdateEquipmentViewModel(_repository);

        RefreshEquipmentsCommand = new RelayCommand(RefreshEquipmentsFnc, RefreshEquipmentsCE);

        ShowAllEquipmentCommnad = new RelayCommand(ShowAllEquipmentFnc, ShowAllEquipmentCE);
        ShowAddEquipmentCommand = new RelayCommand(ShowAddEquipmentFnc, ShowAddEquipmentCE);
        ShowUpdateEquipmentCommand = new RelayCommand(ShowUpdateEquipmentFnc, ShowUpdateEquipmentCE);
        RemoveEquipmentCommand = new RelayCommand(RemoveEquipmentFnc, RemoveEquipmentCE);
    }

    public async void RefreshEquipments()
    {
        var list = await _repository.GetAllAsync();
        Equipments = new ObservableCollection<Equipment>(list);
        ClearSelected();
    }

    private void RefreshEquipmentsFnc() => RefreshEquipments();
    private bool RefreshEquipmentsCE() => true;

    private bool ShowAllEquipmentCE() => true;
    private void ShowAllEquipmentFnc() => ShowSection(TopSection.All);

    private bool ShowAddEquipmentCE() => true;
    private void ShowAddEquipmentFnc() => ShowSection(TopSection.Add);

    private bool ShowUpdateEquipmentCE() => true;
    private void ShowUpdateEquipmentFnc() => ShowSection(TopSection.Update);

    private bool RemoveEquipmentCE() => true;
    private async void RemoveEquipmentFnc()
    {
        if (SelectedEquipment is not null)
            await _repository.DeleteAsync(SelectedEquipment.Id);

        RefreshEquipments();
    }

    private void ShowSection(TopSection section)
    {
        switch (section)
        {
            case TopSection.All:
                ClearSelected();
                CurrentEquipmentView = this;
                break;
            case TopSection.Add:
                ClearSelected();
                CurrentEquipmentView = AddEquipmentVM;
                break;
            case TopSection.Update:
                UpdateEquipmentVM.InjectSelectedEquipment(SelectedEquipment!);
                CurrentEquipmentView = UpdateEquipmentVM;
                break;
            default:
                break;
        }
    }

    private void ClearSelected() => SelectedEquipment = null;
}
