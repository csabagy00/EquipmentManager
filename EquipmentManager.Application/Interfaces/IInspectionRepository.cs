using EquipmentManager.Domain.Entities;

namespace EquipmentManager.Application.Interfaces;

public interface IInspectionRepository
{
    Task<List<Inspection>> GetAllAsync();
    Task<Inspection?> GetByIdAsync(int id);
    Task AddAsync(Inspection component);
    Task UpdateAsync(Inspection component);
    Task DeleteAsync(int id);
}
