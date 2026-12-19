using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static G_NET_82_EF04.Models.Enums;

namespace G_NET_82_EF04.Models
{
    internal class Transaction
    {
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string Note { get; set; } = null!;

        //Navigation Prop
        public Account Account { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
    }
}
