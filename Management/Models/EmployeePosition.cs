using System;
using System.Collections.Generic;

namespace Management.Models;

public partial class EmployeePosition
{
    public Guid? Id { get; set; }

    public Guid EmployeeId { get; set; }

    public Guid PositionId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Position Position { get; set; } = null!;
}
