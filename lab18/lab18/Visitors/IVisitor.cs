using lab18.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab18.Visitors
{
    public interface IVisitor
    {
        void VisitOrder(Order order);
    }
}
