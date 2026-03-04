using lab18.Visitors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab18.Core
{
    public interface IOrderElement
    {
        void Accept(Visitors.IVisitor visitor);
    }
}
