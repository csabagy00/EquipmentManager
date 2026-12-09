using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentManager.Infrastructure.Data.Repositories;

public class TechnicianRepository(AppDbContext context) : ITechnicianRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(Technician technician)
    {
        await _context.Technicians.AddAsync(technician);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var tech = await _context.Technicians.FindAsync(id);

        if (tech is null)
            return;

        _context.Technicians.Remove(tech);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Technician>> GetAllAsync()
    {
        return await _context.Technicians.ToListAsync();
    }

    public async Task<Technician?> GetByIdAsync(int id)
    {
        return await _context.Technicians.FindAsync(id);
    }

    public async Task UpdateAsync(Technician tech)
    {
        _context.Technicians.Update(tech);
        await _context.SaveChangesAsync();
    }
}