using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using EquipmentManager.Domain.Enums;
using EquipmentManager.View.Commands;

namespace EquipmentManager.View.ViewModels;

public class UpdateEquipmentViewModel : ViewModelBase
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

    private Status _status;
    public Status Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    public Equipment SelectedEquipment { get; set; }

    public IEnumerable<Status> StatusOptions { get; } = Enum.GetValues<Status>();

    public RelayCommand UpdateEquipmentCommand { get; set; }

    public UpdateEquipmentViewModel(IEquipmentRepository equipmentRepository)
    {
        _eqipmentRepository = equipmentRepository;
        UpdateEquipmentCommand = new RelayCommand(UpdateEquipmentFnc, UpdateEquipmentCE);
    }

    public void InjectSelectedEquipment(Equipment equipment)
    {
        SelectedEquipment = equipment;
        Name = SelectedEquipment.Name;
        SerialNumber = SelectedEquipment.SerialNumber;
        Status = SelectedEquipment.Status;
    }

    private bool UpdateEquipmentCE() => true;

    private async void UpdateEquipmentFnc()
    {
        if (Name == SelectedEquipment.Name && SerialNumber == SelectedEquipment.SerialNumber && Status == SelectedEquipment.Status) //a popup window could say to the user that it was not updated
            return;

        SelectedEquipment.Name = Name;
        SelectedEquipment.SerialNumber = SerialNumber;
        SelectedEquipment.Status = Status;

        await _eqipmentRepository.UpdateAsync(SelectedEquipment);
    }
}
