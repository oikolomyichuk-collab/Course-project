using Service.Models;
using Service.Services;
using System;
using System.Linq;
using System.Windows.Forms;
using ModelOrder = Service.Models.Order;

namespace WinFormsApp1
{
    public partial class Order : Form
    {
        private PlatformManager manager;
        private Category category;
        private ClientUser performer;
        private ClientUser currentUser;
        private Form previousForm;

        public Order(
            PlatformManager manager,
            Category category,
            ClientUser performer,
            ClientUser currentUser,
            Form previousForm)
        {
            InitializeComponent();

            this.manager = manager;
            this.category = category;
            this.performer = performer;
            this.currentUser = currentUser;
            this.previousForm = previousForm;

            LoadOrders();
        }

        private void LoadOrders()
        {
            label3.Text = performer.Name;

            label1.Visible = false;
            label2.Visible = false;
            label4.Visible = false;
            label5.Visible = false;

            radioButton1.Visible = false;
            radioButton2.Visible = false;
            radioButton3.Visible = false;
            radioButton4.Visible = false;

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            var orders = manager.Orders
                .Where(o => o.Creator != null &&
                            o.Creator.Id == performer.Id &&
                            o.Category != null &&
                            o.Category.Id == category.Id)
                .Take(4)
                .ToList();

            if (orders.Count > 0)
                FillOrder(label1, radioButton1, orders[0]);

            if (orders.Count > 1)
                FillOrder(label2, radioButton2, orders[1]);

            if (orders.Count > 2)
                FillOrder(label4, radioButton3, orders[2]);

            if (orders.Count > 3)
                FillOrder(label5, radioButton4, orders[3]);
        }

        private void FillOrder(Label label, RadioButton radioButton, ModelOrder order)
        {
            label.Text = $"{order.Title} - {order.Price} грн";
            label.Visible = true;

            radioButton.Tag = order;
            radioButton.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentUser == null || currentUser is Guest)
            {
                MessageBox.Show("Для замовлення потрібно увійти в систему!");
                return;
            }

            RadioButton selectedRadio = null;

            if (radioButton1.Checked)
                selectedRadio = radioButton1;
            else if (radioButton2.Checked)
                selectedRadio = radioButton2;
            else if (radioButton3.Checked)
                selectedRadio = radioButton3;
            else if (radioButton4.Checked)
                selectedRadio = radioButton4;

            if (selectedRadio == null)
            {
                MessageBox.Show("Виберіть замовлення!");
                return;
            }

            var selectedOrder = selectedRadio.Tag as ModelOrder;

            if (selectedOrder == null)
            {
                MessageBox.Show("Помилка вибору замовлення!");
                return;
            }

            Pay pay = new Pay(
                manager,
                $"{selectedOrder.Title} - {selectedOrder.Price} грн",
                currentUser,
                this
            );

            pay.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }
    }
}