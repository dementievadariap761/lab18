using lab18.Visitors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab18.Core
{
    public class Order : IOrderElement
    {
        public string ClientName { get; }
        public string Phone { get; }
        public string Email { get; }
        public decimal Amount { get; }

        public Order(string name, string phone, string email, decimal amount)
        {
            ClientName = name;
            Phone = phone;
            Email = email;
            Amount = amount;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitOrder(this);
        }
    }
}
