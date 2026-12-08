
using EquipmentManager.Application.Interfaces;

namespace EquipmentManager.Application.ViewModels;

public class EquipmentViewModel
{
    private readonly IEquipmentRepository _repository;

    public EquipmentViewModel(IEquipmentRepository repository)
    {
        _repository = repository;
    }


}
