using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using EquipmentManager.View.Commands;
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

    public RelayCommand RefreshEquipmentsCommand { get; set; }

    private readonly IEquipmentRepository _repository;

    public EquipmentViewModel(IEquipmentRepository repository)
    {
        _repository = repository;
        RefreshEquipments();

        RefreshEquipmentsCommand = new RelayCommand(RefreshEquipmentsFnc, RefreshEquipmentsCE);
    }

    public async void RefreshEquipments()
    {
        var list = await _repository.GetAllAsync();
        Equipments = new ObservableCollection<Equipment>(list);
    }

    private void RefreshEquipmentsFnc() => RefreshEquipments();
    private bool RefreshEquipmentsCE() => true;
}
