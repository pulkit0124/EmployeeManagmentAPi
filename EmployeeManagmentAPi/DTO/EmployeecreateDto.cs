using System.ComponentModel.DataAnnotations;

public class EmployeeCreateDto
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; }

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [Phone]
    public string Phone { get; set; }

    [Required]
    public List<string> Departments { get; set; }

    [Required]
    public List<AddressDto> Addresses { get; set; }
}