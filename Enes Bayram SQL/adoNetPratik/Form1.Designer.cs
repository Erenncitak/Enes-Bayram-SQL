namespace adoNetPratik
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbl_name = new System.Windows.Forms.Label();
            this.txt_isim = new System.Windows.Forms.TextBox();
            this.lbl_soyisim = new System.Windows.Forms.Label();
            this.txt_soyisim = new System.Windows.Forms.TextBox();
            this.lbl_emailAdres = new System.Windows.Forms.Label();
            this.txt_emailAdres = new System.Windows.Forms.TextBox();
            this.lbl_telefonNo = new System.Windows.Forms.Label();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.lbl_id = new System.Windows.Forms.Label();
            this.btn_kayitEkle = new System.Windows.Forms.Button();
            this.btn_kayitlariGuncelle = new System.Windows.Forms.Button();
            this.btn_kayitSil = new System.Windows.Forms.Button();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(761, 248);
            this.dataGridView1.TabIndex = 0;
            // 
            // lbl_name
            // 
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_name.Location = new System.Drawing.Point(12, 289);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(55, 22);
            this.lbl_name.TabIndex = 1;
            this.lbl_name.Text = "İsim:";
            // 
            // txt_isim
            // 
            this.txt_isim.Location = new System.Drawing.Point(137, 289);
            this.txt_isim.Multiline = true;
            this.txt_isim.Name = "txt_isim";
            this.txt_isim.Size = new System.Drawing.Size(253, 22);
            this.txt_isim.TabIndex = 0;
            // 
            // lbl_soyisim
            // 
            this.lbl_soyisim.AutoSize = true;
            this.lbl_soyisim.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_soyisim.Location = new System.Drawing.Point(12, 325);
            this.lbl_soyisim.Name = "lbl_soyisim";
            this.lbl_soyisim.Size = new System.Drawing.Size(91, 22);
            this.lbl_soyisim.TabIndex = 1;
            this.lbl_soyisim.Text = "Soyisim:";
            // 
            // txt_soyisim
            // 
            this.txt_soyisim.Location = new System.Drawing.Point(137, 325);
            this.txt_soyisim.Multiline = true;
            this.txt_soyisim.Name = "txt_soyisim";
            this.txt_soyisim.Size = new System.Drawing.Size(253, 22);
            this.txt_soyisim.TabIndex = 1;
            // 
            // lbl_emailAdres
            // 
            this.lbl_emailAdres.AutoSize = true;
            this.lbl_emailAdres.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_emailAdres.Location = new System.Drawing.Point(12, 361);
            this.lbl_emailAdres.Name = "lbl_emailAdres";
            this.lbl_emailAdres.Size = new System.Drawing.Size(127, 22);
            this.lbl_emailAdres.TabIndex = 1;
            this.lbl_emailAdres.Text = "Email Adres:";
            // 
            // txt_emailAdres
            // 
            this.txt_emailAdres.Location = new System.Drawing.Point(137, 361);
            this.txt_emailAdres.Multiline = true;
            this.txt_emailAdres.Name = "txt_emailAdres";
            this.txt_emailAdres.Size = new System.Drawing.Size(253, 22);
            this.txt_emailAdres.TabIndex = 2;
            // 
            // lbl_telefonNo
            // 
            this.lbl_telefonNo.AutoSize = true;
            this.lbl_telefonNo.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_telefonNo.Location = new System.Drawing.Point(12, 397);
            this.lbl_telefonNo.Name = "lbl_telefonNo";
            this.lbl_telefonNo.Size = new System.Drawing.Size(116, 22);
            this.lbl_telefonNo.TabIndex = 1;
            this.lbl_telefonNo.Text = "Telefon No:";
            // 
            // txt_id
            // 
            this.txt_id.Location = new System.Drawing.Point(520, 289);
            this.txt_id.Multiline = true;
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(253, 22);
            this.txt_id.TabIndex = 2;
            // 
            // lbl_id
            // 
            this.lbl_id.AutoSize = true;
            this.lbl_id.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_id.Location = new System.Drawing.Point(478, 289);
            this.lbl_id.Name = "lbl_id";
            this.lbl_id.Size = new System.Drawing.Size(36, 22);
            this.lbl_id.TabIndex = 1;
            this.lbl_id.Text = "ID:";
            // 
            // btn_kayitEkle
            // 
            this.btn_kayitEkle.Location = new System.Drawing.Point(425, 392);
            this.btn_kayitEkle.Name = "btn_kayitEkle";
            this.btn_kayitEkle.Size = new System.Drawing.Size(112, 29);
            this.btn_kayitEkle.TabIndex = 4;
            this.btn_kayitEkle.Text = "Kayıt Ekle";
            this.btn_kayitEkle.UseVisualStyleBackColor = true;
            this.btn_kayitEkle.Click += new System.EventHandler(this.btn_kayitEkle_Click);
            // 
            // btn_kayitlariGuncelle
            // 
            this.btn_kayitlariGuncelle.Location = new System.Drawing.Point(543, 392);
            this.btn_kayitlariGuncelle.Name = "btn_kayitlariGuncelle";
            this.btn_kayitlariGuncelle.Size = new System.Drawing.Size(112, 29);
            this.btn_kayitlariGuncelle.TabIndex = 5;
            this.btn_kayitlariGuncelle.Text = "Kayıt Güncelle";
            this.btn_kayitlariGuncelle.UseVisualStyleBackColor = true;
            this.btn_kayitlariGuncelle.Click += new System.EventHandler(this.btn_kayitlariGuncelle_Click);
            // 
            // btn_kayitSil
            // 
            this.btn_kayitSil.Location = new System.Drawing.Point(661, 392);
            this.btn_kayitSil.Name = "btn_kayitSil";
            this.btn_kayitSil.Size = new System.Drawing.Size(112, 29);
            this.btn_kayitSil.TabIndex = 6;
            this.btn_kayitSil.Text = "Kayıt Sil";
            this.btn_kayitSil.UseVisualStyleBackColor = true;
            this.btn_kayitSil.Click += new System.EventHandler(this.btn_kayitSil_Click);
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(134, 397);
            this.maskedTextBox1.Mask = "(999) 000-0000";
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(256, 20);
            this.maskedTextBox1.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(786, 446);
            this.Controls.Add(this.maskedTextBox1);
            this.Controls.Add(this.btn_kayitSil);
            this.Controls.Add(this.btn_kayitlariGuncelle);
            this.Controls.Add(this.btn_kayitEkle);
            this.Controls.Add(this.lbl_telefonNo);
            this.Controls.Add(this.txt_emailAdres);
            this.Controls.Add(this.lbl_emailAdres);
            this.Controls.Add(this.txt_soyisim);
            this.Controls.Add(this.lbl_soyisim);
            this.Controls.Add(this.txt_id);
            this.Controls.Add(this.txt_isim);
            this.Controls.Add(this.lbl_id);
            this.Controls.Add(this.lbl_name);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.TextBox txt_isim;
        private System.Windows.Forms.Label lbl_soyisim;
        private System.Windows.Forms.TextBox txt_soyisim;
        private System.Windows.Forms.Label lbl_emailAdres;
        private System.Windows.Forms.TextBox txt_emailAdres;
        private System.Windows.Forms.Label lbl_telefonNo;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.Label lbl_id;
        private System.Windows.Forms.Button btn_kayitEkle;
        private System.Windows.Forms.Button btn_kayitlariGuncelle;
        private System.Windows.Forms.Button btn_kayitSil;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
    }
}

