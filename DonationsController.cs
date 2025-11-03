using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Daf.Api.Data;
using Daf.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace Daf.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DonationsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        public DonationsController(ApplicationDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public ApplicationDbContext Get_db()
        {
            return _db;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDonation([FromBody] CreateDonationDto dto, ApplicationDbContext _db)
        {
            // get user id from JWT "sub"
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // -- Stripe example (test) --
            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)Math.Round(dto.Amount * 100m),
                Currency = string.IsNullOrEmpty(dto.Currency) ? "zar" : dto.Currency.ToLower(),
                PaymentMethod = dto.PaymentMethodId,
                ConfirmationMethod = "manual",
                Confirm = true,
                Description = $"Donation by user {userId}"
            };

            var service = new PaymentIntentService();
            PaymentIntent intent;
            try
            {
                intent = await service.CreateAsync(options);
            }
            catch (StripeException ex)
            {
                return BadRequest(new { error = ex.Message });
            }

            var donation = new Donation
            {
                ApplicationUserId = userId,
                Amount = dto.Amount,
                Currency = dto.Currency ?? "ZAR",
                IsRecurring = dto.IsRecurring,
                PaymentProvider = "Stripe",
                PaymentReference = intent.Id,
                CreatedAt = DateTime.UtcNow
            };
            _ = _db.Donations.Add(donation);
            await _db.SaveChangesAsync();

            return Ok(new { status = intent.Status, donationId = donation.Id });
        }
    }

    public class CreateDonationDto
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "ZAR";
        public bool IsRecurring { get; set; } = false;
        public string PaymentMethodId { get; set; } // from Stripe Elements
    }
}

