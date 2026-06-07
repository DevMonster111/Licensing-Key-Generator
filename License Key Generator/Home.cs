using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Generate_Key_From_HardwareInfo;
using System.IO;

namespace License_Key_Generator
{
    public partial class Home : Form
    {
        public static string p_id = null;
        public static string p_key = null;
        public static string date = null;
        public static string time = null;
        
        public Home()
        {
            InitializeComponent();
            timer_dateTime.Start();
            lbl_lenth.Text = "";
        }
        
        private void Home_Load(object sender, EventArgs e)
        {
          
        }
        public string toHex(string inp)
        {
            string outp = string.Empty;
            char[] value = inp.ToCharArray();
            foreach (char L in value)
            {
                int V = Convert.ToInt32(L);
                outp += string.Format("$c*0%r#e456]7{0:X}kdjdh$8%hfkh&hw[hf*+()", V);
            }
            return outp;
        }
        private void btn_generate_key_Click(object sender, EventArgs e)
        {
            int lenth = txt_insertProId.TextLength;  
            if(txt_pname.Text == "")
            {
                MessageBox.Show("Insert Product Name", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txt_pname.Select();
            }
            else if(txt_insertProId.Text == "")
            {
                MessageBox.Show("Insert Product ID", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txt_insertProId.Select();
            }
            else if(lenth < 39)
            {
                lbl_lenth.Text = "Lenth is Short: "+Convert.ToString(lenth)+"Char";
            }
            else if( lenth > 39)
            {
                lbl_lenth.Text = "Lenth is Long: " + Convert.ToString(lenth) + "Char";
            }
            else if(lenth == 39)
            {
                string pid = txt_insertProId.Text;
                string pname = txt_pname.Text;
                string concat = pname +"-"+ pid;
                txt_pkey.Text = toHex(concat);
            }
            
        }

        private void btn_saveLicenseKey_Click(object sender, EventArgs e)
        {
            
        }
        private void timer_dateTime_Tick(object sender, EventArgs e)
        {
          
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(txt_pkey.Text == "")
            {
                MessageBox.Show("Key not generated...!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            Clipboard.SetText(txt_pkey.Text);
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(txt_pkey.Text == "")
            {
                MessageBox.Show("Key not generated...!", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                try
                {
                    var dir = Path.GetFullPath("Generated Keys");
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                    File.WriteAllText(Path.Combine(dir, "Product Key of " + txt_pname.Text + " - Machine ID ("+txt_insertProId.Text+")" +".txt"), txt_pkey.Text);
                    MessageBox.Show("Key File Created Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Error when creating file...!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } 
        }

    }
}
