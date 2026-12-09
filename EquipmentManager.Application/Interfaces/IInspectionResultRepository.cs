using EquipmentManager.Domain.Entities;

namespace EquipmentManager.Application.Interfaces;

public interface IInspectionResultRepository
{
    Task<List<InspectionResult>> GetAllAsync();
    Task<InspectionResult?> GetByIdAsync(int id);
    Task AddAsync(InspectionResult component);
    Task UpdateAsync(InspectionResult component);
    Task DeleteAsync(int id);
}
