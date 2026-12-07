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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=MarketStok;Integrated Security=True;TrustServerCertificate=True");
        private void Form3_Load(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLURUNLER", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox1.DisplayMember = "URUNAD";
            comboBox1.ValueMember = "URUNID";
            comboBox1.DataSource = dt;


            SqlDataAdapter da2 = new SqlDataAdapter("execute SatisListesi ", baglanti);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            dataGridView1.DataSource = dt2;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT FIYAT, STOK FROM TBLURUNLER WHERE URUNID=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", comboBox1.SelectedValue);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                lblFiyat.Text = dr["FIYAT"].ToString();
                lblStok.Text = dr["STOK"].ToString();
            }
            baglanti.Close();

            decimal fiyat = Convert.ToDecimal(lblFiyat.Text);
            decimal stok = numericUpDown1.Value;

             label8.Text = (fiyat * stok).ToString();   


        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            decimal fiyat = Convert.ToDecimal(lblFiyat.Text);
            decimal stok = numericUpDown1.Value;

            label8.Text = (fiyat * stok).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (numericUpDown1.Value > Convert.ToInt32(lblStok.Text))
            {
                MessageBox.Show("yeterli stok yok ");
                return; 

            }
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO TBLSATISLAR (URUNID, ADET, TOPLAM, TARIH) values (@p1, @p2, @p3, @p4)", baglanti);
            komut.Parameters.AddWithValue("@p1", comboBox1.SelectedValue);
            komut.Parameters.AddWithValue("@p2", numericUpDown1.Value);
            komut.Parameters.AddWithValue("@p3", decimal.Parse(label8.Text));
            komut.Parameters.AddWithValue("@p4", DateTime.Today);
            komut.ExecuteNonQuery();
            baglanti.Close();

            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("UPDATE TBLURUNLER SET STOK=STOK-@p1 WHERE URUNID=@p2", baglanti);
            komut2.Parameters.AddWithValue("@p1", numericUpDown1.Value);
            komut2.Parameters.AddWithValue("@p2", comboBox1.SelectedValue);
            komut2.ExecuteNonQuery();
            baglanti.Close();
            
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("execute SatisListesi ", baglanti);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;

            comboBox1_SelectedIndexChanged(sender, e);

        }
    }
}
