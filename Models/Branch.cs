using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF04.Models
{
    internal class Branch
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        //Navigation Prop
        public Manager Manager { get; set; } = null!;
        public int ManagerID { get; set; }
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
