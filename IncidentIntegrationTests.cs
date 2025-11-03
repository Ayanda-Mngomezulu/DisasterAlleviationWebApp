using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using DisasterAlleviationApp.Data;
using DisasterAlleviationApp.Models;

namespace CrimeReportApp.Tests
{
    public class IncidentIntegrationTests
    {
        [Fact]
        public async Task Save_Incident_To_Database()
        {
            // Arrange: Create a new in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            using (ApplicationDbContext ctx = new ApplicationDbContext(options))
            {
                // Act: Add and save a new incident
                var incident = new Incident
                {
                    Title = "Test Flood",
                    Description = "This is a test flood incident.",
                    Location = "Zone A",
                    Date = DateTime.UtcNow,
                    Severity = "Low"
                };

                object value = ctx.Incidents.Add(incident);
                await ctx.SaveChangesAsync();

                // Assert: Check if the incident was successfully saved
                var saved = await ctx.Incidents.FirstOrDefaultAsync(static i => i.Title == "Test Flood");
                Assert.NotNull(saved);
                Assert.Equal("Zone A", saved.Location);
                Assert.Equal("Low", saved.Severity);
            }
        }
    }

    internal class ApplicationDbContext(object options)
    {
        public object Incidents { get; internal set; }

        internal async Task SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }

    internal class DbContextOptionsBuilder<T>
    {
        public DbContextOptionsBuilder()
        {
        }

        internal object UseInMemoryDatabase(string v)
        {
            throw new NotImplementedException();
        }
    }
}
