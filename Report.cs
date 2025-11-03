using System;

namespace Daf.Api.Models
{
    public class Report
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public string FilePath { get; set; }
    }
}

