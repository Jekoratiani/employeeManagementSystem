using System;
using System.Collections.Generic;

namespace Management.Models;

public partial class Employee
{
    public Guid Id { get; set; }

    public string EmployeeName { get; set; } = null!;

    public string EmployeePassword { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<EmployeePosition> EmployeePositions { get; set; } = new List<EmployeePosition>();

    public virtual ICollection<ProjectParticipant> ProjectParticipants { get; set; } = new List<ProjectParticipant>();

    public virtual ICollection<TaskParticipant> TaskParticipants { get; set; } = new List<TaskParticipant>();
}
