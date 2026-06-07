using System.ComponentModel.DataAnnotations;

namespace vehicle.Models;
public class Vehicle
{
    [Key]
    [Required(ErrorMessage = "Registration Number is required.")]
    [StringLength(20, ErrorMessage = "Registration Number cannot exceed 20 characters.")]
    [Display(Name = "Registration Number")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Owner Name is required.")]
    [StringLength(100, ErrorMessage = "Owner Name cannot exceed 100 characters.")]
    [Display(Name = "Owner Name")]
    public string OwnerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    [Display(Name = "Address")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vehicle Brand is required.")]
    [Display(Name = "Vehicle Brand")]
    public string VehicleBrand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Manufacture Year is required.")]
    [Range(1886, 2027, ErrorMessage = "Manufacture Year must be between 1886 and 2027.")]
    [Display(Name = "Manufacture Year")]
    public int ManufactureYear { get; set; }

    [Required(ErrorMessage = "Cylinder Capacity is required.")]
    [Range(1, 20000, ErrorMessage = "Cylinder Capacity must be between 1 and 20,000 cc.")]
    [Display(Name = "Cylinder Capacity (cc)")]
    public int CylinderCapacity { get; set; }

    [Required(ErrorMessage = "Vehicle Color is required.")]
    [Display(Name = "Vehicle Color")]
    public string VehicleColor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fuel Type is required.")]
    [Display(Name = "Fuel Type")]
    public string FuelType { get; set; } = string.Empty;
}
