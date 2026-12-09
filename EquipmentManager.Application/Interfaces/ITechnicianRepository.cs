using EquipmentManager.Domain.Entities;

namespace EquipmentManager.Application.Interfaces;

public interface ITechnicianRepository
{
    Task<List<Technician>> GetAllAsync();
    Task<Technician?> GetByIdAsync(int id);
    Task AddAsync(Technician component);
    Task UpdateAsync(Technician component);
    Task DeleteAsync(int id);
}
