using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentManager.Infrastructure.Data.Repositories;

public class InspectionResultRepository(AppDbContext context) : IInspectionResultRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(InspectionResult inspectionResult)
    {
        await _context.InspectionResults.AddAsync(inspectionResult);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var inspectionResult = await _context.InspectionResults.FindAsync(id);

        if (inspectionResult is null)
            return;

        _context.InspectionResults.Remove(inspectionResult);
        await _context.SaveChangesAsync();
    }

    public async Task<List<InspectionResult>> GetAllAsync()
    {
        return await _context.InspectionResults.ToListAsync();
    }

    public async Task<InspectionResult?> GetByIdAsync(int id)
    {
        return await _context.InspectionResults.FindAsync(id);
    }

    public async Task UpdateAsync(InspectionResult inspectionResult)
    {
        _context.InspectionResults.Update(inspectionResult);
        await _context.SaveChangesAsync();
    }
}