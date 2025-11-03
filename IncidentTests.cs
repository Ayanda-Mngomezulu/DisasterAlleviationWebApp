using Xunit;
using DisasterAlleviationApp.Models;
using System;

namespace DisasterAlleviationApp.Tests
{
    public class IncidentTests
    {
        [Fact]
        public void Can_Create_Incident()
        {
            var inc = new Incident
            {
                Title = "Flood",
                Description = "Test flood",
                Location = "Town A",
                Date = DateTime.UtcNow,
                Severity = "High"
            };
            Assert.Equal("Flood", inc.Title);
            Assert.Equal("High", inc.Severity);
        }
    }
}
