using System;
using System.Linq;
using System.Threading.Tasks;
using Daf.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
// If you want to use Stripe, uncomment the next line and add Stripe.net package:
// using Stripe;

namespace Daf.Api.Services
{
    public class RecurringService
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;
        private readonly ILogger<RecurringService> _logger;

        public RecurringService(ApplicationDbContext db, IConfiguration config, ILogger<RecurringService> logger)
        {
            _db = db;
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// This will be called by Hangfire on the configured schedule.
        /// NOTE: make this idempotent and safe to re-run.
        /// </summary>
        public async Task ProcessRecurringDonations()
        {
            _logger.LogInformation("RecurringService: ProcessRecurringDonations started at {time}", DateTime.UtcNow);

            // Get recurring donations (you may want to filter by active project, last charged date, etc.)
            var recurring = await _db.Donations
                .Where(d => d.IsRecurring)
                .ToListAsync();

            if (!recurring.Any())
            {
                _logger.LogInformation("No recurring donations found.");
                return;
            }

            foreach (var donation in recurring)
            {
                try
                {
                    // Basic demo behavior: create a simple "processed" record in logs or update a flag.
                    // Replace this with actual payment processing (Stripe Subscription or saved payment method).
                    _logger.LogInformation("Processing recurring donation id={donationId} amount={amount}", donation.Id, donation.Amount);

                    // === OPTIONAL: If you integrate Stripe, you would charge here.
                    // Example (illustrative only — you must store CustomerId + PaymentMethodId):
                    //
                    // StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
                    // var paymentIntentService = new PaymentIntentService();
                    // var pi = await paymentIntentService.CreateAsync(new PaymentIntentCreateOptions {
                    //    Amount = (long)(donation.Amount * 100),
                    //    Currency = donation.Currency?.ToLower() ?? "zar",
                    //    Customer = donation.StripeCustomerId,             // you must store this
                    //    PaymentMethod = donation.StripePaymentMethodId,   // you must store this
                    //    OffSession = true,
                    //    Confirm = true,
                    //    Description = $"Recurring donation #{donation.Id}"
                    // });

                    // update donation record or create transaction record
                    donation.CreatedAt = DateTime.UtcNow; // or set LastChargedAt in a new property
                }
                catch (Exception ex)
                {
                    // handle decline or transient error — log, notify, or mark for retry
                    _logger.LogError(ex, "Error processing recurring donation id={id}", donation.Id);
                }
            }

            await _db.SaveChangesAsync();
            _logger.LogInformation("RecurringService: ProcessRecurringDonations finished at {time}", DateTime.UtcNow);
        }
    }
}
