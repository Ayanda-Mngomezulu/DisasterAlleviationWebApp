using System.Collections.Generic;

namespace Daf.Api.Models
{
    public enum ProjectStatus { Proposed, Active, Completed, Paused }

    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Proposed;
        public ICollection<VolunteerAssignment> Assignments { get; set; }
    }
}

