using ComputerManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerManagement.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        if (await dbContext.Pcs.AnyAsync())
        {
            return;
        }

        var processorType = new ComponentType
        {
            Abbreviation = "CPU",
            Name = "Processor"
        };

        var graphicsType = new ComponentType
        {
            Abbreviation = "GPU",
            Name = "Graphics Card"
        };

        var storageType = new ComponentType
        {
            Abbreviation = "SSD",
            Name = "Solid State Drive"
        };

        var intel = new ComponentManufacturer
        {
            Abbreviation = "INT",
            FullName = "Intel",
            FoundationDate = new DateOnly(1968, 7, 18)
        };

        var nvidia = new ComponentManufacturer
        {
            Abbreviation = "NVD",
            FullName = "NVIDIA",
            FoundationDate = new DateOnly(1993, 4, 5)
        };

        var samsung = new ComponentManufacturer
        {
            Abbreviation = "SMSG",
            FullName = "Samsung",
            FoundationDate = new DateOnly(1969, 1, 13)
        };

        var processor = new Component
        {
            Code = "CPU0000001",
            Name = "Intel Core Ultra 7",
            Description = "Intel CPU",
            ComponentManufacturer = intel,
            ComponentType = processorType
        };

        var graphicsCard = new Component
        {
            Code = "GPU0000001",
            Name = "NVIDIA RTX 5070",
            Description = "Fancy GPU",
            ComponentManufacturer = nvidia,
            ComponentType = graphicsType
        };

        var storageDrive = new Component
        {
            Code = "SSD0000001",
            Name = "Samsung 990 EVO 1TB",
            Description = "Nice fast SSD",
            ComponentManufacturer = samsung,
            ComponentType = storageType
        };

        var gamingPc = new Pc
        {
            Name = "Gaming Beast X",
            Weight = 12.5f,
            Warranty = 36,
            CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),
            Stock = 5,
            PcComponents = new List<PcComponent>
            {
                new() { Component = processor, Amount = 1 },
                new() { Component = graphicsCard, Amount = 1 },
                new() { Component = storageDrive, Amount = 2 }
            }
        };

        var officePc = new Pc
        {
            Name = "Office Mini Pro",
            Weight = 4.2f,
            Warranty = 24,
            CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0),
            Stock = 12,
            PcComponents = new List<PcComponent>
            {
                new() { Component = processor, Amount = 1 },
                new() { Component = storageDrive, Amount = 1 }
            }
        };

        var creatorPc = new Pc
        {
            Name = "Creator Studio Z",
            Weight = 8.7f,
            Warranty = 48,
            CreatedAt = new DateTime(2026, 3, 20, 8, 15, 0),
            Stock = 3,
            PcComponents = new List<PcComponent>
            {
                new() { Component = processor, Amount = 1 },
                new() { Component = graphicsCard, Amount = 1 },
                new() { Component = storageDrive, Amount = 2 }
            }
        };

        dbContext.Pcs.AddRange(gamingPc, officePc, creatorPc);
        await dbContext.SaveChangesAsync();
    }
}
