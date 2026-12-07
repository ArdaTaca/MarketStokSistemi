using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace MarketStokSistemi
{
    public partial class Form4 : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=MarketStok;Integrated Security=True;TrustServerCertificate=True");
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // en çok satanlaatr
            baglanti.Open();    
            SqlDataAdapter da = new SqlDataAdapter("execute EnCokSatan", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();

            // stoğu 5 ten az olanalr
            baglanti.Open();
            SqlDataAdapter da2 = new SqlDataAdapter("select URUNAD ,STOK from TBLURUNLER where Stok < 5", baglanti);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;
            baglanti.Close();

            //ciro
            baglanti.Open();
            SqlDataAdapter da3 = new SqlDataAdapter("select sum(TOPLAM) as Ciro from TBLSATISLAR", baglanti);
            DataTable dt3 = new DataTable();
            da3.Fill(dt3);
            label1.Text = dt3.Rows[0]["Ciro"].ToString() + " TL";
            baglanti.Close();
        }
    }
}
