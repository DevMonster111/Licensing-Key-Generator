using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace License_Key_Generator
{
    public partial class Login : Form
    {
        private static string pass = "coreDeveloper";
        private static string pin = "7832123";
        public Login()
        {
            InitializeComponent();
            AcceptButton = btn_login;
        }

        private void button1_Click(object sender, EventArgs e)
        {   
            if(txt_password.Text == "")
            {
                MessageBox.Show("Password Required","Passsord",MessageBoxButtons.OK,MessageBoxIcon.Stop);
                txt_password.Select();
            }
            else if(txt_pin.Text == "")
            {
                MessageBox.Show("Pin Required", "Pin", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txt_pin.Select();
            }
            if(txt_password.Text != "" && txt_pin.Text != "")
            {
                if(pass == txt_password.Text && pin == txt_pin.Text)
                {
                    this.Hide();
                    Home obj = new Home();
                    obj.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid Passeord or Pin", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
        }
    }
}
