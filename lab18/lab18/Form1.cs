using lab18.Core;
using lab18.Visitors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введіть ім'я клієнта.");
                return false;
            }

            if (!mtbPhone.MaskFull)
            {
                MessageBox.Show("Введіть коректний номер телефону.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введіть коректний Email.");
                return false;
            }

            if (!decimal.TryParse(mtbAmount.Text, out _))
            {
                MessageBox.Show("Введіть коректну суму.");
                return false;
            }

            return true;
        }

        private Order CreateOrder()
        {
            decimal amount = decimal.Parse(mtbAmount.Text);

            return new Order(
                txtName.Text,
                mtbPhone.Text,
                txtEmail.Text,
                amount
            );
        }
        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void btnSms_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var order = CreateOrder();
            IVisitor visitor = new SmsVisitor();
            order.Accept(visitor);
        }
        private void btnEmail_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var order = CreateOrder();
            IVisitor visitor = new EmailVisitor();
            order.Accept(visitor);
        }
    }
}
