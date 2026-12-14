using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Matgary.Core.Entities.Entity
{
    public class ApplicationUser  : IdentityUser 
    {
        public string? DisplayName { get; set; }

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
