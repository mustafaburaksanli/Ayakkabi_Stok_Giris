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
    public partial class Form2 : Form
    {
        ListViewItem secilisatir;
        public Form2()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            ListViewItem satir = new ListViewItem();
            satir.Text = txtAyakkabıMarkası.Text;
            satir.SubItems.Add(txtRenk.Text);
            satir.SubItems.Add (numNumara.Value.ToString());
            satir.SubItems.Add(numFiyat.Value.ToString());

            listVeri.Items.Add(satir);

            txtAyakkabıMarkası.Clear();
            txtRenk.Clear();
            numNumara.Value = 0;
            numFiyat.Value = 0;
            txtAyakkabıMarkası.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult mesaj = MessageBox.Show("Silmek İstediğinize Emin Misiniz ? ", "Bilgilendirme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (mesaj == DialogResult.Yes)
            {
                foreach (ListViewItem item in listVeri.SelectedItems)
                {
                    listVeri.Items.Remove(item);
                }
            }
           
            else
            {
                MessageBox.Show("Silme İşlemi İptal Edildi.");
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void listVeri_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Delete)
            {
                btnSil_Click(null,null);
            }
        }

        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSil_Click(null,null);
        }

        private void düzenleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            secilisatir = listVeri.SelectedItems[0];
            txtAyakkabıMarkası.Text = secilisatir.Text;
            txtRenk.Text = secilisatir.SubItems[1].Text;
            numNumara.Value =Convert.ToDecimal(secilisatir.SubItems[2].Text);
            numFiyat.Value = Convert.ToDecimal(secilisatir.SubItems[3].Text);

            btnEkle.Visible = false;

        }


    }
}
