using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace RentCarApp.Models;

[Table("MsEmployee")]
public partial class MsEmployee
{
    [Key]
    public string Employee_id { get; set; } = null!;

    public string name { get; set; } = null!;

    public string? position { get; set; }

    public string? email { get; set; }

    public string? phone_number { get; set; }

    public virtual ICollection<TrMaintenance> TrMaintenances { get; set; } = new List<TrMaintenance>();
}
