using System.ComponentModel.DataAnnotations;

public class AddressDto
{
    [Required]
    [MaxLength(100)]
    public string City { get; set; }

    [Required]
    [MaxLength(100)]
    public string State { get; set; }

    [Required]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "ZipCode must be a 6-digit number.")]
    public string ZipCode { get; set; }
}