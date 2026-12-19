using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static G_NET_82_EF04.Models.Enums;

namespace G_NET_82_EF04.Models
{
    internal class Account
    {

        public string AccountNumber { get; set; } = null!;
        public int CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime OpeningDate  { get; set; }

        //Navigation Prop
        public Branch Branch { get; set; } = null!;
        public string BranchCode { get; set; } = null!;
        public ICollection<Transaction> Transaction { get; set; } = new List<Transaction>();
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();



    }
}
