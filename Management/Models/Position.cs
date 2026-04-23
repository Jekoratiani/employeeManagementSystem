using System;
using System.Collections.Generic;

namespace Management.Models;

public partial class Position
{
    public Guid Id { get; set; }

    public string PositionName { get; set; } = null!;

    public virtual ICollection<EmployeePosition> EmployeePositions { get; set; } = new List<EmployeePosition>();
}
