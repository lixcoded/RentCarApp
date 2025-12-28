using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCarApp.Models;

[Table("MsCustomer")]
public partial class MsCustomer
{
    [Key]
    public string Customer_id { get; set; } = null!;

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    public string email { get; set; } = null!;

    [Required(ErrorMessage = "Password wajib diisi")]
    [DataType(DataType.Password)]
    public string password { get; set; } = null!;


    [NotMapped] 
    [Required(ErrorMessage = "Konfirmasi password wajib diisi")]
    [Compare("password", ErrorMessage = "Password tidak cocok")]
    [DataType(DataType.Password)]
    public string re_password { get; set; } = null!;

    [Required(ErrorMessage = "Nama wajib diisi")]
    public string name { get; set; } = null!;

    public string? phone_number { get; set; }

    public string? address { get; set; }

    public string? driver_license_number { get; set; }

    public virtual ICollection<TrRental> TrRentals { get; set; } = new List<TrRental>();
}