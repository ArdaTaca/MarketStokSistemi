using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarketStokSistemi
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=MarketStok;Integrated Security=True;TrustServerCertificate=True");
        private void Form2_Load(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLURUNLER", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUrun.Text == "" || txtFiyat.Text== "" || txtStok.Text == "")
            {
                MessageBox.Show("Olmaz bu iş"); 
                return;

            }
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO TBLURUNLER (URUNAD, FIYAT, STOK) values (@p1, @p2, @p3)", baglanti);
            komut.Parameters.AddWithValue("@p1", txtUrun.Text);
            komut.Parameters.AddWithValue("@p2", decimal.Parse(txtFiyat.Text));
            komut.Parameters.AddWithValue("@p3", int.Parse(txtStok.Text));
            komut.ExecuteNonQuery();
            MessageBox.Show("Ürün Eklendi");
            baglanti.Close();
            Form2_Load(sender, e);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update TBLURUNLER set URUNAD=@p1, FIYAT=@p2, STOK=@p3 where URUNID=@p4", baglanti);
            komut.Parameters.AddWithValue("@p1", txtUrun.Text);
            komut.Parameters.AddWithValue("@p2", decimal.Parse(txtFiyat.Text));
            komut.Parameters.AddWithValue("@p3", int.Parse(txtStok.Text));
            komut.Parameters.AddWithValue("@p4", dataGridView1.CurrentRow.Cells["URUNID"].Value);
            komut.ExecuteNonQuery();
            MessageBox.Show("Ürün Güncellendi");
            baglanti.Close();
            Form2_Load(sender, e);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtUrun.Text = dataGridView1.Rows[secilen].Cells["URUNAD"].Value.ToString();
            txtFiyat.Text = dataGridView1.Rows[secilen].Cells["FIYAT"].Value.ToString();
            txtStok.Text = dataGridView1.Rows[secilen].Cells["STOK"].Value.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand kmd = new SqlCommand("DELETE FROM TBLURUNLER WHERE URUNID=@p1", baglanti);
                kmd.Parameters.AddWithValue("@p1", dataGridView1.CurrentRow.Cells["URUNID"].Value);
                kmd.ExecuteNonQuery
                    ();
                MessageBox.Show("Ürün Silindi");
            }
            catch
            {
                MessageBox.Show("Bu ürünün satışı var, silinemez");
            }
            baglanti.Close();
            Form2_Load(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtUrun.Text = "";
            txtFiyat.Text = "";
            txtStok.Text = "";
        }
    }
}
