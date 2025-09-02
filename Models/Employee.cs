
using System;
using System.Collections.Generic;

namespace ASPCoreWebAPICRUD.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Department { get; set; }

    public decimal? Salary { get; set; }

    public bool IsActive { get; set; }
}
