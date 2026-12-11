
namespace EquipmentManager.View.ViewModels;

public class MainSideBarViewModel : ViewModelBase
{
    private bool _isDashboardSelected;
    public bool IsDashboardSelected
    {
        get => _isDashboardSelected;
        set { _isDashboardSelected = value; OnPropertyChanged(); }
    }

    private bool _isEquipmentSelected;
    public bool IsEquipmentSelected
    {
        get => _isEquipmentSelected;
        set { _isEquipmentSelected = value; OnPropertyChanged(); }
    }

    private bool _isComponentSelected;
    public bool IsComponentSelected
    {
        get => _isComponentSelected;
        set { _isComponentSelected = value; OnPropertyChanged(); }
    }

    private bool _isTechnicianSelected;
    public bool IsTechnicianSelected
    {
        get => _isTechnicianSelected;
        set { _isTechnicianSelected = value; OnPropertyChanged(); }
    }

    private bool _isInspectionSelected;
    public bool IsInspectionSelected
    {
        get => _isInspectionSelected;
        set { _isInspectionSelected = value; OnPropertyChanged(); }
    }

    private bool _isMaintenanceSelected;
    public bool IsMaintenanceSelected
    {
        get => _isMaintenanceSelected;
        set { _isMaintenanceSelected = value; OnPropertyChanged(); }
    }

    public bool IsAnySeleceted => IsDashboardSelected || IsEquipmentSelected || IsComponentSelected || IsTechnicianSelected || IsInspectionSelected || IsMaintenanceSelected;
}
