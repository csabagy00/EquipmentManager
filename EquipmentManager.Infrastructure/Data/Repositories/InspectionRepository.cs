using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentManager.Infrastructure.Data.Repositories;

public class InspectionRepository(AppDbContext context) : IInspectionRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(Inspection inspection)
    {
        await _context.Inspections.AddAsync(inspection);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var inspection = await _context.Inspections.FindAsync(id);

        if (inspection is null)
            return;

        _context.Inspections.Remove(inspection);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Inspection>> GetAllAsync()
    {
        return await _context.Inspections.ToListAsync();
    }

    public async Task<Inspection?> GetByIdAsync(int id)
    {
        return await _context.Inspections.FindAsync(id);
    }

    public async Task UpdateAsync(Inspection inspection)
    {
        _context.Inspections.Update(inspection);
        await _context.SaveChangesAsync();
    }
}
