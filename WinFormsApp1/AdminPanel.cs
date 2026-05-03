using Service.Models;
using Service.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class AdminPanel : Form
    {
        private PlatformManager manager;
        private Admin adm;
        public event Action CategoriesChanged;
        public AdminPanel(PlatformManager manager, Admin adm)
        {
            InitializeComponent();
            this.manager = manager;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введіть назву категорії");
                return;
            }

            bool result = manager.AddCategory(new Category(name));
            if (result)
            {
                MessageBox.Show("Категорія створена!");

                CategoriesChanged?.Invoke();
            }
            else
            {
                MessageBox.Show("Категорія з такою назвою вже існує!");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox2.Text.Trim().ToLower();
            new Category(name);
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введіть назву категорії");
                return;
            }

            bool result = manager.DeleteCategory(name);

            if (result)
            {
                MessageBox.Show("Категорія видалена!");
                CategoriesChanged?.Invoke();
            }
            else
            {
                MessageBox.Show("Категорії неіснує!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string title = textBox3.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введіть назву об'яви");
                return;
            }

            bool result = manager.RemoveOrder(title);

            MessageBox.Show(result ? "Об'ява видалена!" : "Об'ява неіснує!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string login = textBox4.Text.Trim();

            bool result = manager.BlockUser(login);

            MessageBox.Show(result ? "Користувача заблоковано" : "Не знайдено або вже заблокований");


        }


        private void button5_Click(object sender, EventArgs e)
        {
            string login = textBox4.Text.Trim();

            bool result = manager.UnblockUser(login);

            MessageBox.Show(result ? "Користувача розблоковано" : "Не знайдено або вже активний");


        }
    }
}
