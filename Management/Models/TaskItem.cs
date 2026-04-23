using System;
using System.Collections.Generic;

namespace Management.Models;

public partial class TaskItem
{
    public Guid Id { get; set; }

    public string TaskName { get; set; } = null!;

    public string TaskStatus { get; set; } = null!;

    public Guid ProjectId { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<TaskParticipant> TaskParticipants { get; set; } = new List<TaskParticipant>();
}
