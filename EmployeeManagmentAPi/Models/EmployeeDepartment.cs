using System;
using System.Collections.Generic;

namespace EmployeeManagmentAPi.Models;

public partial class EmployeeDepartment
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public string DepartmentName { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
