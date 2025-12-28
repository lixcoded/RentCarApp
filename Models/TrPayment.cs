using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace RentCarApp.Models;

[Table("TrPayment")]
public partial class TrPayment 
{
    [Key]
    public string Payment_id { get; set; } = null!;

    public DateTime payment_date { get; set; }

    public decimal? amount { get; set; }

    public string? payment_method { get; set; }
    [ForeignKey("Rental_id")]
    public string? Rental_id { get; set; }

    public virtual TrRental? Rental { get; set; }
}
