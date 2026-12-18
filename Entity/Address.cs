using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Address
    {

        public int Id { get; set; }
        public string Province { get; set; }
        public string? City { get; set; }
        public string FullAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string LicensePlate { get; set; }
        public string Unit { get; set; }
        public string PostalCode { get; set; }
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

    }
}
