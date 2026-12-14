using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Core.Entities.Entity
{
    public class Address 

    {
        public int Id {  get; set; }
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Street { get; set; } = null!;

        public string City { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string UserId { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;

    }
}
