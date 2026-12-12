using EquipmentManager.View.Commands;
using EquipmentManager.View.Enums;

namespace EquipmentManager.View.ViewModels;

public class MainSideBarViewModel : ViewModelBase
{
    private readonly Action<MainSection> _onSectionSelected;

    private bool _isDashboardSelected;
    public bool IsDashboardSelected
    {
        get => _isDashboardSelected;
        set { _isDashboardSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsAnySelected)); }
    }

    private bool _isEquipmentSelected;
    public bool IsEquipmentSelected
    {
        get => _isEquipmentSelected;
        set { _isEquipmentSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsAnySelected)); }
    }

    private bool _isComponentSelected;
    public bool IsComponentSelected
    {
        get => _isComponentSelected;
        set { _isComponentSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsAnySelected)); }
    }

    private bool _isTechnicianSelected;
    public bool IsTechnicianSelected
    {
        get => _isTechnicianSelected;
        set { _isTechnicianSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsAnySelected)); }
    }

    private bool _isInspectionSelected;
    public bool IsInspectionSelected
    {
        get => _isInspectionSelected;
        set { _isInspectionSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsAnySelected)); }
    }

    private bool _isMaintenanceTaskSelected;
    public bool IsMaintenanceTaskSelected
    {
        get => _isMaintenanceTaskSelected;
        set { _isMaintenanceTaskSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsAnySelected)); }
    }

    private bool _isAnySeleceted;
    public bool IsAnySelected
    {
        get => GetIsAnySelected();
        set { _isAnySeleceted = value; OnPropertyChanged(); }
    }

    public RelayCommand ShowDashboardCommand { get; set; }
    public RelayCommand ShowEquipmentCommand { get; set; }
    public RelayCommand ShowComponentsCommand { get; set; }
    public RelayCommand ShowTechniciansCommand { get; set; }
    public RelayCommand ShowInspectionsCommand { get; set; }
    public RelayCommand ShowMaintenanceTaskCommand { get; set; }


    public MainSideBarViewModel(Action<MainSection> onSectionSelected)
    {
        _onSectionSelected = onSectionSelected;
        ShowDashboardCommand = new RelayCommand(ShowDashboardCommandFnc, ShowDashboardCommandCE);
        ShowEquipmentCommand = new RelayCommand(ShowEquipmentCommandFnc, ShowEquipmentCommandCE);
        ShowComponentsCommand = new RelayCommand(ShowComponentsCommandFnc, ShowComponentsCommandCE);
        ShowTechniciansCommand = new RelayCommand(ShowTechniciansCommandFnc, ShowTechniciansCommandCE);
        ShowInspectionsCommand = new RelayCommand(ShowInspectionsCommandFnc, ShowInspectionsCommandCE);
        ShowMaintenanceTaskCommand = new RelayCommand(ShowMaintenanceTaskCommandFnc, ShowMaintenanceTaskCommandCE);
    }

    private bool GetIsAnySelected() => IsDashboardSelected ||
            IsEquipmentSelected ||
            IsComponentSelected ||
            IsTechnicianSelected ||
            IsInspectionSelected ||
            IsMaintenanceTaskSelected;

    private void ShowDashboardCommandFnc() => _onSectionSelected(MainSection.Dashboard);
    private bool ShowDashboardCommandCE() => true;

    private void ShowEquipmentCommandFnc() => _onSectionSelected(MainSection.Equipments);
    private bool ShowEquipmentCommandCE() => true;

    private void ShowComponentsCommandFnc() => _onSectionSelected(MainSection.Components);
    private bool ShowComponentsCommandCE() => true;

    private void ShowTechniciansCommandFnc() => _onSectionSelected(MainSection.Technicians);
    private bool ShowTechniciansCommandCE() => true;

    private void ShowInspectionsCommandFnc() => _onSectionSelected(MainSection.Inspections);
    private bool ShowInspectionsCommandCE() => true;

    private void ShowMaintenanceTaskCommandFnc() => _onSectionSelected(MainSection.MaintenanceTask);
    private bool ShowMaintenanceTaskCommandCE() => true;
}
