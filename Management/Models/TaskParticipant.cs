using System;
using System.Collections.Generic;

namespace Management.Models;

public partial class TaskParticipant
{
    public Guid Id { get; set; }

    public Guid TaskId { get; set; }

    public Guid EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual TaskItem Task { get; set; } = null!;
}
