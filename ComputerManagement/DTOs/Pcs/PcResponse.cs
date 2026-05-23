namespace ComputerManagement.DTOs.Pcs;

public record PcResponse(
    int Id,
    string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock);
