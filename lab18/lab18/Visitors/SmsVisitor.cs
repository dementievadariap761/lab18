using lab18.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab18.Visitors
{
    public class SmsVisitor : IVisitor
    {
        public void VisitOrder(Order order)
        {
            MessageBox.Show(
                $"SMS підтвердження відправлено на {order.Phone}\n" +
                $"Клієнт: {order.ClientName}\n" +
                $"Сума: {order.Amount} грн",
                "SMS підтвердження",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
