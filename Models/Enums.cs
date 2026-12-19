using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF04.Models
{
    internal class Enums
    {
        public enum CustomerType
        {
            Individual = 1,
            Business = 2
        }
        public enum TransactionType
        {
            Deposit = 1,
            Withdrawal = 2,
            Transfer = 3
        }
        public enum OwnershipType
        {
            Primary = 1,
            CoHolder = 2
        }
        public enum AccountStatus
        {
            Active = 1,
            Closed = 2
        }
        public enum AccountType 
        { 
            Savings = 1, 
            Current = 2,
            Business = 3 
        }

    }
}
