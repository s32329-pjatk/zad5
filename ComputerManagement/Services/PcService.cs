using ComputerManagement.Data;
using ComputerManagement.DTOs.Pcs;
using ComputerManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerManagement.Services;

public class PcService(AppDbContext dbContext)
{
    public async Task<IReadOnlyList<PcResponse>> GetAllAsync()
    {
        return await dbContext.Pcs
            .OrderBy(pc => pc.Id)
            .Select(pc => new PcResponse(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock))
            .ToListAsync();
    }

    public async Task<PcResponse?> GetByIdAsync(int id)
    {
        return await dbContext.Pcs
            .Where(pc => pc.Id == id)
            .Select(pc => new PcResponse(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock))
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<PcComponentResponse>?> GetComponentsAsync(int id)
    {
        var pcExists = await dbContext.Pcs.AnyAsync(pc => pc.Id == id);
        if (!pcExists)
        {
            return null;
        }

        return await dbContext.PcComponents
            .Where(pcComponent => pcComponent.PcId == id)
            .OrderBy(pcComponent => pcComponent.ComponentCode)
            .Select(pcComponent => new PcComponentResponse(
                pcComponent.ComponentCode,
                pcComponent.Component!.Name,
                pcComponent.Component.Description,
                pcComponent.Component.ComponentManufacturer!.FullName,
                pcComponent.Component.ComponentType!.Name,
                pcComponent.Amount))
            .ToListAsync();
    }

    public async Task<PcResponse> CreateAsync(PcRequest request)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        dbContext.Pcs.Add(pc);
        await dbContext.SaveChangesAsync();

        return MapPc(pc);
    }

    public async Task<PcResponse?> UpdateAsync(int id, PcRequest request)
    {
        var pc = await dbContext.Pcs.FindAsync(id);
        if (pc is null)
        {
            return null;
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await dbContext.SaveChangesAsync();

        return MapPc(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await dbContext.Pcs.FindAsync(id);
        if (pc is null)
        {
            return false;
        }

        dbContext.Pcs.Remove(pc);
        await dbContext.SaveChangesAsync();

        return true;
    }

    private static PcResponse MapPc(Pc pc)
    {
        return new PcResponse(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock);
    }
}
