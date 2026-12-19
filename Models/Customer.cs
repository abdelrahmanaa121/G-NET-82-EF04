using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static G_NET_82_EF04.Models.Enums;

namespace G_NET_82_EF04.Models
{
    internal class Customer
    {
        public int ID { get; set; }
        public string Address { get; set; } = null!;
        public DateTime DOB { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public CustomerType CutomerType { get; set; }
        public string NationalID { get; set; } = null!;

        //Navigation Prop
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    }
}
