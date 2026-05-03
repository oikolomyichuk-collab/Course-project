using Service.Models;
using Service.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Serv : Form
    {
        private PlatformManager manager;
        private Category category;
        private ClientUser currentUser;
        private Form previousForm;

        private ClientUser performer1;
        private ClientUser performer2;
        private ClientUser performer3;

        public Serv(PlatformManager manager, Category category, ClientUser currentUser, Form previousForm)
        {
            InitializeComponent();

            this.manager = manager;
            this.category = category;
            this.currentUser = currentUser;
            this.previousForm = previousForm;

            this.Load += Serv_Load;

            linkLabel3.LinkClicked += linkLabel3_LinkClicked;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            linkLabel4.LinkClicked += linkLabel4_LinkClicked;
        }

        private void Serv_Load(object sender, EventArgs e)
        {
            this.Text = "Послуги: " + category.Name;
            LoadPerformers();
        }

        private void LoadPerformers()
        {
            label3.Visible = false;
            label2.Visible = false;
            label5.Visible = false;

            linkLabel3.Visible = false;
            linkLabel1.Visible = false;
            linkLabel4.Visible = false;

            var performers = manager.Orders
                .Where(o => o.Category != null &&
                            o.Category.Id == category.Id &&
                            o.Creator != null &&
                            o.Creator != currentUser)
                .GroupBy(o => o.Creator)
                .Take(3)
                .ToList();

            if (performers.Count == 0)
            {
                label3.Text = "У цій категорії поки немає оголошень";
                label3.Visible = true;
                return;
            }

            if (performers.Count > 0)
            {
                performer1 = performers[0].Key;
                FillPerformer(label3, linkLabel3, performer1, performers[0]);
            }

            if (performers.Count > 1)
            {
                performer2 = performers[1].Key;
                FillPerformer(label2, linkLabel1, performer2, performers[1]);
            }

            if (performers.Count > 2)
            {
                performer3 = performers[2].Key;
                FillPerformer(label5, linkLabel4, performer3, performers[2]);
            }
        }

        private void FillPerformer(Label nameLabel, LinkLabel infoLink, ClientUser performer, IGrouping<ClientUser, Service.Models.Order> ordersGroup)
        {
            var orders = ordersGroup.ToList();

            decimal minPrice = orders.Min(o => o.Price);
            decimal maxPrice = orders.Max(o => o.Price);

            nameLabel.Text = performer.Name;
            nameLabel.Visible = true;

            infoLink.Text =
                $"Оцінка: {performer.Rating}/5\n" +
                $"Вартість послуг: від {minPrice} грн до {maxPrice} грн\n" +
                $"На сайті: 0 днів";

            infoLink.Visible = true;
        }

        private void OpenOrderForm(ClientUser performer)
        {
            if (performer == null)
                return;

            WinFormsApp1.Order orderForm = new WinFormsApp1.Order(
                manager,
                category,
                performer,
                currentUser,
                this
            );

            orderForm.Show();
            this.Hide();
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenOrderForm(performer1);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenOrderForm(performer2);
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenOrderForm(performer3);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}