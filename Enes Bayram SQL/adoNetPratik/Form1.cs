using adoNetPratik.model;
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

namespace adoNetPratik
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=localhost;Initial Catalog=adonet;User ID=sa;Encrypt=False;password=1");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           dataGridView1.DataSource= kayitlariGetir();
        }

        public List<Musteri> kayitlariGetir()
        {
            List<Musteri> musteriList = new List<Musteri>();
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from musteri",con); // executeReader();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Musteri musteri = new Musteri();
                musteri.id = Convert.ToInt32(dr["id"].ToString());
                musteri.isim = dr["isim"].ToString();
                musteri.soyisim = dr["soyisim"].ToString();
                musteri.emailAdres = dr["emailAdres"].ToString();
                musteri.telefonNo = dr["telefonNo"].ToString();
                musteriList.Add(musteri);
            }
            con.Close();

            return musteriList;
        }

        public void kayitEkle()
        {
            Musteri musteriList = new Musteri();
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into musteri (isim,soyisim,emailAdres,telefonNo) values (@isim,@soyisim,@emailAdres,@telefonNo)", con);
            cmd.Parameters.AddWithValue("@isim", txt_isim.Text);
            cmd.Parameters.AddWithValue("@soyisim", txt_soyisim.Text);
            cmd.Parameters.AddWithValue("@emailAdres", txt_emailAdres.Text);
            cmd.Parameters.AddWithValue("@telefonNo", maskedTextBox1.Text);
            int sonuc = cmd.ExecuteNonQuery();
            con.Close();
            if (sonuc == 1)
            {
                MessageBox.Show("Kayıt işlemi başarılı bir şekilde oluşturulmuştur.", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = kayitlariGetir();
                txt_isim.Text = string.Empty;
                txt_soyisim.Text = string.Empty;
                txt_emailAdres.Text = string.Empty;
                maskedTextBox1.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Kayıt işlemi yapılırken hata!!!", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void kayitGuncelle()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("update musteri set emailAdres=@emailAdres where id=@id",con);
            cmd.Parameters.AddWithValue("@emailAdres", txt_emailAdres.Text);
            cmd.Parameters.AddWithValue("@id",Convert.ToInt32(txt_id.Text));
            int sonuc = cmd.ExecuteNonQuery();
            con.Close();
            if (sonuc == 1)
            {
                MessageBox.Show("Kayıt güncelleştirme işlemi başarı ile tamamlanmıştır.","Bilgilendirme",MessageBoxButtons.OK,MessageBoxIcon.Information);
                dataGridView1.DataSource = kayitlariGetir();
                txt_isim.Text=string.Empty;
                txt_soyisim.Text = string.Empty;
                txt_emailAdres.Text = string.Empty;
                txt_id.Text = string.Empty;
                maskedTextBox1.Text = string.Empty;
            }
            else 
            {
                MessageBox.Show("Güncelleştirme başarısız!!", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        
        public void kayitSil()
        {
            con.Open();
            SqlCommand cdm = new SqlCommand("delete from musteri where id=@id", con);
            cdm.Parameters.AddWithValue("@id",Convert.ToInt32(txt_id.Text));
            int sonuc = cdm.ExecuteNonQuery();
            con.Close();
            if (sonuc == 1)
            {
                MessageBox.Show("Silme işleminiz başarılı bir şekilde gerçekleşmiştir.", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = kayitlariGetir();
                txt_id.Text =string.Empty;
                txt_isim.Text=string.Empty;
                txt_soyisim.Text = string.Empty;
                txt_emailAdres.Text = string.Empty;
                maskedTextBox1.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Silme işleminiz başarısız.","Bilgilendirme",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }
        private void btn_kayitEkle_Click(object sender, EventArgs e)
        {
            kayitEkle();
        }

        private void btn_kayitlariGuncelle_Click(object sender, EventArgs e)
        {
            kayitGuncelle();
        }

        private void btn_kayitSil_Click(object sender, EventArgs e)
        {
            kayitSil();
        }
    }
}
