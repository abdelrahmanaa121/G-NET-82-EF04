using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static G_NET_82_EF04.Models.Enums;

namespace G_NET_82_EF04.Models
{
    internal class CustomerAccount
    {
        public Customer Customer { get; set; } = null!;
        public int CustomerID { get; set; }
        public Account Account { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public DateTime OwnershipStartDate { get; set; }
       


    }
}
