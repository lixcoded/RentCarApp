using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCarApp.Models;

[Table("MsCar")]
public partial class MsCar
{
    [Key] 
    public string Car_id { get; set; } = null!;

    public string name { get; set; } = null!;

    public string? model { get; set; }

    public int? year { get; set; }

    public string? license_Plate { get; set; }

    public int? number_of_car_seats { get; set; }

    public string? transmission { get; set; }

    public decimal? price_per_day { get; set; }

    public bool? status { get; set; }

    public virtual ICollection<MsCarImages> MsCarImages { get; set; } = new List<MsCarImages>();
    public virtual ICollection<TrMaintenance> TrMaintenances { get; set; } = new List<TrMaintenance>();
    public virtual ICollection<TrRental> TrRentals { get; set; } = new List<TrRental>();
}