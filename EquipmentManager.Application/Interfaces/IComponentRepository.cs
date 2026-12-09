using EquipmentManager.Domain.Entities;

namespace EquipmentManager.Application.Interfaces;

public interface IComponentRepository
{
    Task<List<Component>> GetAllAsync();
    Task<Component?> GetByIdAsync(int id);
    Task AddAsync(Component component);
    Task UpdateAsync(Component component);
    Task DeleteAsync(int id);
}
