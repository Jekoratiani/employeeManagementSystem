using System;
using System.Collections.Generic;

namespace Management.Models;

public partial class Project
{
    public Guid Id { get; set; }

    public string ProjectName { get; set; } = null!;

    public string? Review { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<ProjectParticipant> ProjectParticipants { get; set; } = new List<ProjectParticipant>();

    public virtual ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
}
