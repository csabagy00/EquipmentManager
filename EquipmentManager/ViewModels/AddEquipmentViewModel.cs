using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Enums;
using EquipmentManager.Domain.Entities;
using EquipmentManager.View.Commands;

namespace EquipmentManager.View.ViewModels;

public class AddEquipmentViewModel : ViewModelBase
{
    private readonly IEquipmentRepository _eqipmentRepository;

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    private string _serialNumber = string.Empty;
    public string SerialNumber
    {
        get => _serialNumber;
        set { _serialNumber = value; OnPropertyChanged(); }
    }

    private Status? _status;
    public Status? Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    public IEnumerable<Status> StatusOptions { get; } = Enum.GetValues<Status>();

    public RelayCommand AddEquipmentCommand { get; set; }

    public AddEquipmentViewModel(IEquipmentRepository equipmentRepository)
    {
        _eqipmentRepository = equipmentRepository;
        AddEquipmentCommand = new RelayCommand(AddEquipmentFnc, AddEquipmentCE);
    }

    private bool AddEquipmentCE() => true;

    private async void AddEquipmentFnc()
    {
        if (Status == null)
            return;

        await _eqipmentRepository.AddAsync(new Equipment(Name, SerialNumber, (Status)Status));

        ClearInputFields();
    }

    private void ClearInputFields()
    {
        Name = string.Empty;
        SerialNumber = string.Empty;
        Status = null;
    }
}
