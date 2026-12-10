using EquipmentManager.Domain.Enums;
using EquipmentManager.View.Commands;
using EquipmentManager.Domain.Entities;

namespace EquipmentManager.View.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    //private readonly IEquipmentRepository _equipmentRepository;
    private EquipmentViewModel _equipmentVM;
    public EquipmentViewModel EquipmentVM
    {
        get => _equipmentVM;
        set { _equipmentVM = value; OnPropertyChanged(); }
    }

    public RelayCommand AddEquipmentCommand { get; set; }

    public MainWindowViewModel(EquipmentViewModel equipmentVM)
    {
        // = equipmentRepository;
        _equipmentVM = equipmentVM;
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
        //_equipmentRepository.AddAsync(equipment);
    }

    private bool CanAddEquipment() => true;
}
