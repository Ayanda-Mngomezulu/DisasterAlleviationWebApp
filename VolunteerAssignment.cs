using System;

namespace Daf.Api.Models
{
    public class VolunteerAssignment
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public string VolunteerId { get; set; }
        public ApplicationUser Volunteer { get; set; }

        public string Role { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}

