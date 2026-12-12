using EquipmentManager.Domain.Enums;

namespace EquipmentManager.View.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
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
}
