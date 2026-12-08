using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentManager.Infrastructure.Data.Repositories;

public class EquipmentRepository(AppDbContext context) : IEquipmentRepository
{
    private readonly AppDbContext _context = context;

    public async Task<List<Equipment>> GetAllAsync()
    {
        return await _context.Equipments.ToListAsync();
    }

    public async Task<Equipment?> GetByIdAsync(int id)
    {
        return await _context.Equipments.FindAsync(id);
    }

    public async Task AddAsync(Equipment equipment)
    {
        await _context.Equipments.AddAsync(equipment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Equipment equipment)
    {
         _context.Equipments.Update(equipment);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);

        if (equipment is null)
            return;

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();
    }
}
