namespace ComputerManagement.DTOs.Pcs;

public record PcComponentResponse(
    string Code,
    string Name,
    string Description,
    string Manufacturer,
    string ComponentType,
    int Amount);
