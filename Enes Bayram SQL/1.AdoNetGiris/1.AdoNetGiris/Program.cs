using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.AdoNetGiris
{
    internal class Program
    {
         static SqlConnection con = new SqlConnection("Data Source=localhost;Initial Catalog=adonet;User ID=sa;Encrypt=False;password=1");
                   
        static void Main(string[] args)
        {
            /*
            // Windows Authentication
            SqlConnection windowsConnectionManual= new SqlConnection("data source=localhost;initial catalog=sqldersleri;integrated security=true");
            // integrated security=true ==> windows authentication ile bağlandığı anlamına gelir
            SqlConnection windowsConnectionAuto = new SqlConnection("Data Source=localhost;Initial Catalog=sqldersleri;Integrated Security=True;Encrypt=False");

            // Sql Server Authentication
            SqlConnection sqlServerConnectionManual = new SqlConnection("data source=localhost; initial catalog=sqldersleri;user id=sa;password=1");
            SqlConnection sqlServerConnectionAuto = new SqlConnection("Data Source=localhost;Initial Catalog=sqldersleri;User ID=sa;Encrypt=True;Trust Server Certificate=True;password=1");
            */

            // LoginTable tablosundaki kayıtarı çekip burada consol'a yazdırmaya çalışalım
            // SqlDataReader

            //kayitlariGetir();
            //kayitEkle("Serhat","3","Personel");
            //kayitEkle("Görkem","5","Personel");
            //kayitEkle("Buse", "6", "Sekreter");
            //kayitGuncelle(4, "Cansel");
            kayitSil(2); //Büyük küçük harf uyumu yok 

        }

        //İNSERT, UPDATE, DELETE = executeNoneQuery();  KAYITLARI GETİRECEKSEK "SELECT" = ExecuteReader(); 


        public static void kayitSil(int id)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("delete from loginTable where id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            int sonuc = cmd.ExecuteNonQuery();
            if(sonuc == 1)
            {
                Console.WriteLine("Kullanıcı başarılı bir şekilde silinmiştir.");
            }
            else
            {
                Console.WriteLine("Silme işlemi başarısız");
            }
            con.Close();
        }


        public static void kayitGuncelle(int id, string kullaniciAdi)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("update loginTable set kullaniciAdi=@kullaniciAdi where id=@id",con);
            cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
            cmd.Parameters.AddWithValue("@id", id);
            int donenSonuc =cmd.ExecuteNonQuery();
            if(donenSonuc == 1)
            {
                Console.WriteLine("Kayıt başarılı bir şekilde güncellendi");
            }
            else
            {
                Console.WriteLine("Güncelleme işlemi başarısız!!");
            }
            con.Close();
        }

        public static void kayitEkle(string kullaniciAdi,string sifre, string yetki)
        {
            // @parametreismi
            con.Open(); //veritabanımıza bağlanmayı aktif hale getiriyoruz
            SqlCommand cmd = new SqlCommand("insert into loginTable (kullaniciAdi,sifre,yetki) values(@kulad,@sifre,@yetki)", con); // "" içinde yazılan kod satırını ssms de querye yazıyormuş gibi yazıp 2. parametre olarakta hangi db dn alacğını belirtiyoruz
            cmd.Parameters.AddWithValue("@kulad", kullaniciAdi); // parametrelere denk gelen değişkenleri atama işlemi yapıyoruz 
            cmd.Parameters.AddWithValue("@sifre", sifre); // metot tanımlarken yazdığım parametrleri @parametreismi verdiğimiz değişkenlere atıyoruz
            cmd.Parameters.AddWithValue("@yetki", yetki);
            int donenSonuc = cmd.ExecuteNonQuery();// Hazırlamış olduğum sorgumu çalıştır anlamına gelir. Başarılı ise dönen değer 1 başarısız ise 0

            if(donenSonuc == 1 )
            {
                Console.WriteLine("Kayıt eklenmiştir.");
            }
            else
            {
                Console.WriteLine("Kayıt eklenirken hata!!");
            }
                con.Close();
        }

        public static void kayitlariGetir() 
        {
            List<Musteri> musteriList = new List<Musteri>(); //veritabanından gelen verileri depolamak için bir list oluşturuyoruz
            SqlConnection con = new SqlConnection("Data Source=localhost;Initial Catalog=adonet;User ID=sa;Encrypt=False;password=1"); // database bağlama işlemi                                                                                                                      //Data Source = localhost; Initial Catalog = adonet; Persist Security Info = True; User ID = sa; Encrypt = False; password = 1

            con.Open(); //Veritabanı bağlantısını kullanıma açıyoruz
            SqlCommand cmd = new SqlCommand("select * from loginTable", con); // yukarıda giriş bilgilerini belirttiğim database'e bağlan ve sanki ssms de query'ye parametre olarak girdiğim ifadenin çıktısını datatype'ı SqlCommand olan cmd isimli değişkene ata
            SqlDataReader dr = cmd.ExecuteReader(); // aldığımız sorguyu execute ederken tipi 'SqlDatReader' a dönüşeceği için dr değişkenine aktarıyoruz 

            while (dr.Read())
            {
                Musteri musteri = new Musteri();
                musteri.id = int.Parse(dr["id"].ToString());
                musteri.kullaniciAdi = dr["kullaniciAdi"].ToString();
                musteri.sifre = dr["sifre"].ToString();
                musteri.yetki = dr["yetki"].ToString();
                musteriList.Add(musteri);
            }
            con.Close();


            foreach (Musteri m in musteriList)
            {
                Console.WriteLine("ID: " + m.id);
                Console.WriteLine("Kullanıcı Adı: " + m.kullaniciAdi);
                Console.WriteLine("Şifre: " + m.sifre);
                Console.WriteLine("Yetki: " + m.yetki);
                Console.WriteLine();
            }
        }
    }
}
