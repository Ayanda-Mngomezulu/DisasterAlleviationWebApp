using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Daf.Api.Services;

namespace Daf.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecurringController(IBackgroundJobClient jobClient, RecurringService service) : ControllerBase, IRecurringController
    {
        private readonly IBackgroundJobClient _jobClient = jobClient;
        private readonly RecurringService _service = service;

        // enqueue immediate background job via Hangfire
        [HttpPost("enqueue")]
        [Authorize(Roles = "Admin")] // restrict in production
        public IActionResult EnqueueNow()
        {
            _jobClient.Enqueue<RecurringService>(static s => s.ProcessRecurringDonations());
            return Ok(new { message = "Recurring job enqueued" });
        }

        // run synchronously (for quick dev test only)
        [HttpPost("run-now")]
        public async Task<IActionResult> RunNow()
        {
            await _service.ProcessRecurringDonations();
            return Ok(new { message = "Recurring run completed" });
        }
    }

    internal interface IRecurringController
    {
    }
}
