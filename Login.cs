using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bakery_managmeny_system
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void userNametb_Click(object sender, EventArgs e)
        {
            if (UNametb.Text == "" || passwordtb.Text == "")
            {
                MessageBox.Show("Messing information!!!!!!");
            }
            else
            {
                if (UNametb.Text == "admin" && passwordtb.Text == "password")
                {
                    Bakery obj = new Bakery();
                    obj.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid User Name or Password!!!!");
                    UNametb.Text = " ";
                    passwordtb.Text = " ";
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
