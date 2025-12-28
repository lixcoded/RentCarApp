using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCarApp.Models;

[Table("TrRental")]
public partial class TrRental
{
    [Key]
    public string Rental_id { get; set; } = null!;

    public DateTime rental_date { get; set; }

    public DateTime? return_date { get; set; }

    public decimal? total_price { get; set; }

    public bool? payment_status { get; set; }


    public string? Customer_id { get; set; }
    public string? Car_id { get; set; }

    [ForeignKey("Car_id")]
    public virtual MsCar? Car { get; set; }

    [ForeignKey("Customer_id")]
    public virtual MsCustomer? Customer { get; set; }

    public virtual ICollection<TrPayment> TrPayments { get; set; } = new List<TrPayment>();
}