using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ComputerManagement.Models;

[Table("Components")]
public class Component
{
    [Key]
    [Required]
    [MaxLength(10)]
    [Column(TypeName = "char(10)")]
    [Unicode(false)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Column("ComponentManufacturersId")]
    public int ComponentManufacturerId { get; set; }

    [Column("ComponentTypesId")]
    public int ComponentTypeId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ComponentManufacturer? ComponentManufacturer { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ComponentType? ComponentType { get; set; }

    public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();
}
