using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Enums;
using EquipmentManager.View.Commands;
using EquipmentManager.Domain.Entities;

namespace EquipmentManager.View.ViewModels;

public class MainWindowViewModel
{
    private readonly IEquipmentRepository _equipmentRepository;

    public RelayCommand AddEquipmentCommand { get; set; }

    public MainWindowViewModel(IEquipmentRepository equipmentRepository)
    {
        _equipmentRepository = equipmentRepository;
        AddEquipmentCommand = new RelayCommand(AddEquipment, CanAddEquipment);
    }

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => _name = value;
    }

    private string _serialNumber = string.Empty;
    public string SerialNumber
    {
        get => _serialNumber;
        set => _serialNumber = value;
    }

    private Status _status;
    public Status Status
    {
        get => _status;
        set => _status = value;
    }

    public IEnumerable<Status> StatusOptions { get; } = Enum.GetValues<Status>();


    private void AddEquipment()
    {
        Equipment equipment = new Equipment(Name, SerialNumber, Status);
        _equipmentRepository.AddAsync(equipment);
    }

    private bool CanAddEquipment() => true;
}
