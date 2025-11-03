using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
 
namespace Daf.Api.Models
    {
        public class ApplicationUser : IdentityUser
        {
            public string FullName { get; set; }
            public ICollection<Donation> Donations { get; set; }
        }
    }

