using System;
using System.Collections.Generic;

namespace EmployeeManagmentAPi.Models;

public partial class EmployeeAddress
{
    public int AddressId { get; set; }

    public int EmployeeId { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? ZipCode { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
