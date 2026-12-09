using EquipmentManager.Application.Interfaces;
using EquipmentManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentManager.Infrastructure.Data.Repositories;

public class ComponentRepository(AppDbContext context) : IComponentRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(Component component)
    {
        await _context.Components.AddAsync(component);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var comp = await _context.Components.FindAsync(id);

        if (comp is null)
            return;

        _context.Components.Remove(comp);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Component>> GetAllAsync()
    {
        return await _context.Components.ToListAsync();
    }

    public async Task<Component?> GetByIdAsync(int id)
    {
        return await _context.Components.FindAsync(id);
    }

    public async Task UpdateAsync(Component component)
    {
        _context.Components.Update(component);
        await _context.SaveChangesAsync();
    }
}
