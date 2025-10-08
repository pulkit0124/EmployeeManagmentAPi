public class EmployeeDto
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public List<string> Departments { get; set; }

    public List<AddressDto> Addresses { get; set; }
}