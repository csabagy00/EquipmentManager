using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Enums;
using EquipmentManager.View.Enums;

namespace EquipmentManager.View.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private object? _currentViewModel;
    public object? CurrentViewModel
    {
        get => _currentViewModel;
        set { _currentViewModel = value; OnPropertyChanged(); }
    }

    private EquipmentViewModel _equipmentVM;
    public EquipmentViewModel EquipmentVM
    {
        get => _equipmentVM;
        set { _equipmentVM = value; OnPropertyChanged(); }
    }

    private MainSideBarViewModel _mainSideBarVM;
    public MainSideBarViewModel MainSideBarVM
    {
        get => _mainSideBarVM;
        set { _mainSideBarVM = value; OnPropertyChanged(); }
    }

    public MainWindowViewModel(IEquipmentRepository equipmentRepository)
    {
        _mainSideBarVM = new MainSideBarViewModel(ShowSection);
        _equipmentVM = new EquipmentViewModel(equipmentRepository);
    }
    public IEnumerable<Status> StatusOptions { get; } = Enum.GetValues<Status>();

    private void ShowSection(MainSection section)
    {
        switch (section)
        {
            case MainSection.Dashboard:
                CurrentViewModel = null;
                break;
            case MainSection.Equipments:
                CurrentViewModel = EquipmentVM;
                break;
            case MainSection.Components:
                CurrentViewModel = null;
                break;
            case MainSection.Technicians:
                CurrentViewModel = null;
                break;
            case MainSection.Inspections:
                CurrentViewModel = null;
                break;
            case MainSection.MaintenanceTask:
                CurrentViewModel = null;
                break;
            default:
                break;
        }
    }
}
