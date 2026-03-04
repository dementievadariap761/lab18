using lab18.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab18.Visitors
{
    public class EmailVisitor : IVisitor
    {
        public void VisitOrder(Order order)
        {
            MessageBox.Show(
                $"Email підтвердження відправлено на {order.Email}\n" +
                $"Клієнт: {order.ClientName}\n" +
                $"Сума: {order.Amount} грн",
                "Email підтвердження",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
