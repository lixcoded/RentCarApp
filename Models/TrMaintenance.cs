using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace RentCarApp.Models;

[Table("TrMaintenance")]
public partial class TrMaintenance
{
    [Key]
    public string Maintenance_id { get; set; } = null!;

    public DateTime maintenance_date { get; set; }

    public string? description { get; set; }

    public decimal? cost { get; set; }
    [ForeignKey("Car_id")]
    public string? Car_id { get; set; }
    [ForeignKey("Employee_id")]
    public string? Employee_id { get; set; }

    public virtual MsCar? Car { get; set; }

    public virtual MsEmployee? Employee { get; set; }
}
