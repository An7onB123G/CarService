using CarService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarService
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            using (var dbcon = new CarServiceContext())
            {
                if (dbcon.Users.Any(u => u.Username == txt_username.Text && u.Password == txt_password.Text))
                {
                    Hide();
                    new MainForm().Show();
                }
                else
                {
                    MessageBox.Show("Грешно потребителско име или парола!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void CheckLoginFields()
        {
            if (txt_username.Text.Length > 0 && txt_password.Text.Length > 0)
            {
                btn_login.Enabled = true;
            }
            else
            {
                btn_login.Enabled = false;
            }
        }

        private void txt_password_TextChanged(object sender, EventArgs e)
        {
            CheckLoginFields();
        }

        private void txt_username_TextChanged(object sender, EventArgs e)
        {
            CheckLoginFields();
        }
    }
}
