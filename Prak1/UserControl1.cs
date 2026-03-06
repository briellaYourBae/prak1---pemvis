using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prak1
{
    public partial class UserControl1: UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string nim = txtnim.Text.Trim  ();
            string nmlngkp = txtnmlngkp.Text.Trim ();   
            string nohp = txtnohp.Text.Trim ();
            string almt = txtalmt.Text.Trim ();
            string prodi = txtprodi.Text.Trim ();

            if (string.IsNullOrWhiteSpace(nim) || string.IsNullOrWhiteSpace(nmlngkp) || string.IsNullOrWhiteSpace(nohp) || string.IsNullOrWhiteSpace(almt) || string.IsNullOrWhiteSpace(prodi))
            {
                MessageBox.Show("Harap isi semua field.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string pesan = $"BIODATA MAHASISWA\nNIM: {nim}\nNama Lengkap: {nmlngkp}\nNo HP: {nohp}\nAlamat: {almt}\nProdi: {prodi}";
            MessageBox.Show(pesan, "Data Berhasil Di Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtnim.Clear();
            txtnmlngkp.Clear();
            txtnohp.Clear();
            txtalmt.Clear();
            txtprodi.Clear();
            txtnim.Focus();
        }

        private void txtnim_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtnmlngkp_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtnohp_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtalmt_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtprodi_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
