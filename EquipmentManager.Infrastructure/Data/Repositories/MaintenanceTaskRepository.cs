using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentManager.Infrastructure.Data.Repositories;

public class MaintenanceTaskRepository(AppDbContext context) : IMaintenanceTaskRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(MaintenanceTask task)
    {
        await _context.MaintenanceTasks.AddAsync(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.MaintenanceTasks.FindAsync(id);

        if (task is null)
            return;

        _context.MaintenanceTasks.Remove(task);
        await _context.SaveChangesAsync();
    }

    public async Task<List<MaintenanceTask>> GetAllAsync()
    {
        return await _context.MaintenanceTasks.ToListAsync();
    }

    public async Task<MaintenanceTask?> GetByIdAsync(int id)
    {
        return await _context.MaintenanceTasks.FindAsync(id);
    }

    public async Task UpdateAsync(MaintenanceTask task)
    {
        _context.MaintenanceTasks.Update(task);
        await _context.SaveChangesAsync();
    }
}