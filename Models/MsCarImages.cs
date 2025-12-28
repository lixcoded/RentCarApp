using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;
namespace RentCarApp.Models;

[Table("MsCarImages")]
public partial class MsCarImages
{
    [Key] 
    public string Image_car_id { get; set; } = null!;

    [ForeignKey("Car_id")]
    public string? Car_id { get; set; }

    public string? image_link { get; set; }

    public virtual MsCar? Car { get; set; }
}