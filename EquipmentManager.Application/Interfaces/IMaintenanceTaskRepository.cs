using EquipmentManager.Domain.Entities;

namespace EquipmentManager.Application.Interfaces;

public interface IMaintenanceTaskRepository
{
    Task<List<MaintenanceTask>> GetAllAsync();
    Task<MaintenanceTask?> GetByIdAsync(int id);
    Task AddAsync(MaintenanceTask component);
    Task UpdateAsync(MaintenanceTask component);
    Task DeleteAsync(int id);
}
