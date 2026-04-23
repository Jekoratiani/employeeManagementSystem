using System;
using System.Collections.Generic;

namespace Management.Models;

public partial class ProjectParticipant
{
    public Guid? Id { get; set; }

    public Guid EmployeeId { get; set; }

    public Guid ProjectId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
