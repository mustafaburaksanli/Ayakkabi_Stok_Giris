using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp28
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if(textBox1.Text =="mustafaburaksanli@gmail.com" && textBox2.Text=="1234")
                    {
                MessageBox.Show("Giriş Başarılı");
                Form2 form2 = new Form2();
                form2.Show();  
	                this.Hide();

            }
            else
            {
                MessageBox.Show("Hatalı Giriş Yaptınız Lütfen Tekrar Deneyiniz.");
            }
        }
    }
}
