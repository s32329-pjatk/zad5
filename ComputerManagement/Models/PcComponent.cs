using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ComputerManagement.Models;

[Table("PCComponents")]
[PrimaryKey(nameof(PcId), nameof(ComponentCode))]
public class PcComponent
{
    public int PcId { get; set; }

    [Required]
    [MaxLength(10)]
    [Column(TypeName = "char(10)")]
    [Unicode(false)]
    public string ComponentCode { get; set; } = string.Empty;

    public int Amount { get; set; }

    public Pc? Pc { get; set; }
    public Component? Component { get; set; }
}
