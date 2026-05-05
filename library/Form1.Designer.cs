namespace library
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage_KtpEkle = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_KitapTuru = new System.Windows.Forms.ComboBox();
            this.txt_ekleAD = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_ekleSayfaSayisi = new System.Windows.Forms.TextBox();
            this.txt_ekleKitapDili = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_ekleYazarAdi = new System.Windows.Forms.TextBox();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.tabPage_KtpSil = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_bul = new System.Windows.Forms.TextBox();
            this.btn_sil = new System.Windows.Forms.Button();
            this.dgw_Sil = new System.Windows.Forms.DataGridView();
            this.tabPage_Duzenle = new System.Windows.Forms.TabPage();
            this.btn_DuzenlemeKaydet = new System.Windows.Forms.Button();
            this.cmb_KtpTuruDuzenle = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_KitapDiliDuzenle = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_YazarAdiDuzenle = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_SayfaSayisiDuzenle = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_KtpAdiDuzenle = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_duzenleARA = new System.Windows.Forms.TextBox();
            this.dgw_duzenle = new System.Windows.Forms.DataGridView();
            this.tabPage_KtpBul = new System.Windows.Forms.TabPage();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_ListeArama = new System.Windows.Forms.TextBox();
            this.dgw_Listele = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage_KtpEkle.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabPage_KtpSil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgw_Sil)).BeginInit();
            this.tabPage_Duzenle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgw_duzenle)).BeginInit();
            this.tabPage_KtpBul.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgw_Listele)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage_KtpEkle);
            this.tabControl1.Controls.Add(this.tabPage_KtpSil);
            this.tabControl1.Controls.Add(this.tabPage_Duzenle);
            this.tabControl1.Controls.Add(this.tabPage_KtpBul);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl1.Location = new System.Drawing.Point(36, 31);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(656, 668);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage_KtpEkle
            // 
            this.tabPage_KtpEkle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_KtpEkle.Controls.Add(this.panel1);
            this.tabPage_KtpEkle.Controls.Add(this.btn_ekle);
            this.tabPage_KtpEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage_KtpEkle.Location = new System.Drawing.Point(4, 27);
            this.tabPage_KtpEkle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPage_KtpEkle.Name = "tabPage_KtpEkle";
            this.tabPage_KtpEkle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPage_KtpEkle.Size = new System.Drawing.Size(648, 637);
            this.tabPage_KtpEkle.TabIndex = 0;
            this.tabPage_KtpEkle.Text = "Kitap Ekle";
            this.tabPage_KtpEkle.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmb_KitapTuru);
            this.panel1.Controls.Add(this.txt_ekleAD);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txt_ekleSayfaSayisi);
            this.panel1.Controls.Add(this.txt_ekleKitapDili);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txt_ekleYazarAdi);
            this.panel1.Location = new System.Drawing.Point(96, 196);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(477, 197);
            this.panel1.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(46, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Kitap Türü :";
            // 
            // cmb_KitapTuru
            // 
            this.cmb_KitapTuru.FormattingEnabled = true;
            this.cmb_KitapTuru.Items.AddRange(new object[] {
            "Roman",
            "Hikaye ",
            "Masal",
            "Macera ",
            "Polisiye",
            "Fantastik",
            "Tarihi ",
            "Bilim kurgu",
            "Aşk ",
            "Korku-gerilim"});
            this.cmb_KitapTuru.Location = new System.Drawing.Point(190, 56);
            this.cmb_KitapTuru.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmb_KitapTuru.Name = "cmb_KitapTuru";
            this.cmb_KitapTuru.Size = new System.Drawing.Size(261, 26);
            this.cmb_KitapTuru.TabIndex = 11;
            // 
            // txt_ekleAD
            // 
            this.txt_ekleAD.Location = new System.Drawing.Point(190, 30);
            this.txt_ekleAD.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_ekleAD.Name = "txt_ekleAD";
            this.txt_ekleAD.Size = new System.Drawing.Size(261, 24);
            this.txt_ekleAD.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 30);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kitap Adı :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(46, 142);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 18);
            this.label5.TabIndex = 9;
            this.label5.Text = "Kitap dili :";
            // 
            // txt_ekleSayfaSayisi
            // 
            this.txt_ekleSayfaSayisi.Location = new System.Drawing.Point(190, 114);
            this.txt_ekleSayfaSayisi.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_ekleSayfaSayisi.Name = "txt_ekleSayfaSayisi";
            this.txt_ekleSayfaSayisi.Size = new System.Drawing.Size(261, 24);
            this.txt_ekleSayfaSayisi.TabIndex = 4;
            // 
            // txt_ekleKitapDili
            // 
            this.txt_ekleKitapDili.Location = new System.Drawing.Point(190, 142);
            this.txt_ekleKitapDili.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_ekleKitapDili.Name = "txt_ekleKitapDili";
            this.txt_ekleKitapDili.Size = new System.Drawing.Size(261, 24);
            this.txt_ekleKitapDili.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 114);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "Sayfa Sayısı :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(46, 86);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "Yazar Adı :";
            // 
            // txt_ekleYazarAdi
            // 
            this.txt_ekleYazarAdi.Location = new System.Drawing.Point(190, 86);
            this.txt_ekleYazarAdi.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_ekleYazarAdi.Name = "txt_ekleYazarAdi";
            this.txt_ekleYazarAdi.Size = new System.Drawing.Size(261, 24);
            this.txt_ekleYazarAdi.TabIndex = 6;
            // 
            // btn_ekle
            // 
            this.btn_ekle.Location = new System.Drawing.Point(287, 409);
            this.btn_ekle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(85, 39);
            this.btn_ekle.TabIndex = 10;
            this.btn_ekle.Text = "Ekle";
            this.btn_ekle.UseVisualStyleBackColor = true;
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);
            // 
            // tabPage_KtpSil
            // 
            this.tabPage_KtpSil.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_KtpSil.Controls.Add(this.label6);
            this.tabPage_KtpSil.Controls.Add(this.txt_bul);
            this.tabPage_KtpSil.Controls.Add(this.btn_sil);
            this.tabPage_KtpSil.Controls.Add(this.dgw_Sil);
            this.tabPage_KtpSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage_KtpSil.Location = new System.Drawing.Point(4, 27);
            this.tabPage_KtpSil.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPage_KtpSil.Name = "tabPage_KtpSil";
            this.tabPage_KtpSil.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPage_KtpSil.Size = new System.Drawing.Size(648, 637);
            this.tabPage_KtpSil.TabIndex = 1;
            this.tabPage_KtpSil.Text = "Kitap Sil";
            this.tabPage_KtpSil.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(41, 32);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 18);
            this.label6.TabIndex = 3;
            this.label6.Text = "Kitap Adı :";
            // 
            // txt_bul
            // 
            this.txt_bul.Location = new System.Drawing.Point(142, 32);
            this.txt_bul.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_bul.Name = "txt_bul";
            this.txt_bul.Size = new System.Drawing.Size(219, 24);
            this.txt_bul.TabIndex = 2;
            this.txt_bul.TextChanged += new System.EventHandler(this.txt_bul_TextChanged);
            // 
            // btn_sil
            // 
            this.btn_sil.Location = new System.Drawing.Point(484, 566);
            this.btn_sil.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(110, 41);
            this.btn_sil.TabIndex = 1;
            this.btn_sil.Text = "Sil";
            this.btn_sil.UseVisualStyleBackColor = true;
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);
            // 
            // dgw_Sil
            // 
            this.dgw_Sil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgw_Sil.Location = new System.Drawing.Point(44, 71);
            this.dgw_Sil.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgw_Sil.Name = "dgw_Sil";
            this.dgw_Sil.ReadOnly = true;
            this.dgw_Sil.RowHeadersWidth = 51;
            this.dgw_Sil.RowTemplate.Height = 24;
            this.dgw_Sil.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgw_Sil.Size = new System.Drawing.Size(550, 479);
            this.dgw_Sil.TabIndex = 0;
            // 
            // tabPage_Duzenle
            // 
            this.tabPage_Duzenle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_Duzenle.Controls.Add(this.btn_DuzenlemeKaydet);
            this.tabPage_Duzenle.Controls.Add(this.cmb_KtpTuruDuzenle);
            this.tabPage_Duzenle.Controls.Add(this.label8);
            this.tabPage_Duzenle.Controls.Add(this.txt_KitapDiliDuzenle);
            this.tabPage_Duzenle.Controls.Add(this.label9);
            this.tabPage_Duzenle.Controls.Add(this.txt_YazarAdiDuzenle);
            this.tabPage_Duzenle.Controls.Add(this.label10);
            this.tabPage_Duzenle.Controls.Add(this.txt_SayfaSayisiDuzenle);
            this.tabPage_Duzenle.Controls.Add(this.label11);
            this.tabPage_Duzenle.Controls.Add(this.label12);
            this.tabPage_Duzenle.Controls.Add(this.txt_KtpAdiDuzenle);
            this.tabPage_Duzenle.Controls.Add(this.label7);
            this.tabPage_Duzenle.Controls.Add(this.txt_duzenleARA);
            this.tabPage_Duzenle.Controls.Add(this.dgw_duzenle);
            this.tabPage_Duzenle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage_Duzenle.Location = new System.Drawing.Point(4, 27);
            this.tabPage_Duzenle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPage_Duzenle.Name = "tabPage_Duzenle";
            this.tabPage_Duzenle.Size = new System.Drawing.Size(648, 637);
            this.tabPage_Duzenle.TabIndex = 2;
            this.tabPage_Duzenle.Text = "Düzenle";
            this.tabPage_Duzenle.UseVisualStyleBackColor = true;
            // 
            // btn_DuzenlemeKaydet
            // 
            this.btn_DuzenlemeKaydet.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_DuzenlemeKaydet.Location = new System.Drawing.Point(433, 564);
            this.btn_DuzenlemeKaydet.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_DuzenlemeKaydet.Name = "btn_DuzenlemeKaydet";
            this.btn_DuzenlemeKaydet.Size = new System.Drawing.Size(145, 57);
            this.btn_DuzenlemeKaydet.TabIndex = 27;
            this.btn_DuzenlemeKaydet.Text = "Düzenlemeyi kaydet";
            this.btn_DuzenlemeKaydet.UseVisualStyleBackColor = true;
            this.btn_DuzenlemeKaydet.Click += new System.EventHandler(this.btn_DuzenlemeKaydet_Click);
            // 
            // cmb_KtpTuruDuzenle
            // 
            this.cmb_KtpTuruDuzenle.FormattingEnabled = true;
            this.cmb_KtpTuruDuzenle.Items.AddRange(new object[] {
            "Roman",
            "Hikaye ",
            "Masal",
            "Macera ",
            "Polisiye",
            "Fantastik",
            "Tarihi ",
            "Bilim kurgu",
            "Aşk ",
            "Korku-gerilim"});
            this.cmb_KtpTuruDuzenle.Location = new System.Drawing.Point(165, 510);
            this.cmb_KtpTuruDuzenle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmb_KtpTuruDuzenle.Name = "cmb_KtpTuruDuzenle";
            this.cmb_KtpTuruDuzenle.Size = new System.Drawing.Size(261, 26);
            this.cmb_KtpTuruDuzenle.TabIndex = 26;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label8.Location = new System.Drawing.Point(32, 596);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 20);
            this.label8.TabIndex = 25;
            this.label8.Text = "Kitap dili :";
            // 
            // txt_KitapDiliDuzenle
            // 
            this.txt_KitapDiliDuzenle.Location = new System.Drawing.Point(165, 596);
            this.txt_KitapDiliDuzenle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_KitapDiliDuzenle.Name = "txt_KitapDiliDuzenle";
            this.txt_KitapDiliDuzenle.Size = new System.Drawing.Size(261, 24);
            this.txt_KitapDiliDuzenle.TabIndex = 24;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label9.Location = new System.Drawing.Point(32, 540);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 20);
            this.label9.TabIndex = 23;
            this.label9.Text = "Yazar Adı :";
            // 
            // txt_YazarAdiDuzenle
            // 
            this.txt_YazarAdiDuzenle.Location = new System.Drawing.Point(165, 540);
            this.txt_YazarAdiDuzenle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_YazarAdiDuzenle.Name = "txt_YazarAdiDuzenle";
            this.txt_YazarAdiDuzenle.Size = new System.Drawing.Size(261, 24);
            this.txt_YazarAdiDuzenle.TabIndex = 22;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label10.Location = new System.Drawing.Point(32, 568);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(112, 20);
            this.label10.TabIndex = 21;
            this.label10.Text = "Sayfa Sayısı :";
            // 
            // txt_SayfaSayisiDuzenle
            // 
            this.txt_SayfaSayisiDuzenle.Location = new System.Drawing.Point(165, 568);
            this.txt_SayfaSayisiDuzenle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_SayfaSayisiDuzenle.Name = "txt_SayfaSayisiDuzenle";
            this.txt_SayfaSayisiDuzenle.Size = new System.Drawing.Size(261, 24);
            this.txt_SayfaSayisiDuzenle.TabIndex = 20;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label11.Location = new System.Drawing.Point(32, 512);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(97, 20);
            this.label11.TabIndex = 19;
            this.label11.Text = "Kitap Türü :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label12.Location = new System.Drawing.Point(32, 484);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(86, 20);
            this.label12.TabIndex = 18;
            this.label12.Text = "Kitap Adı :";
            // 
            // txt_KtpAdiDuzenle
            // 
            this.txt_KtpAdiDuzenle.Location = new System.Drawing.Point(165, 484);
            this.txt_KtpAdiDuzenle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_KtpAdiDuzenle.Name = "txt_KtpAdiDuzenle";
            this.txt_KtpAdiDuzenle.Size = new System.Drawing.Size(261, 24);
            this.txt_KtpAdiDuzenle.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label7.Location = new System.Drawing.Point(32, 22);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 20);
            this.label7.TabIndex = 15;
            this.label7.Text = "Kitap ara :";
            // 
            // txt_duzenleARA
            // 
            this.txt_duzenleARA.Location = new System.Drawing.Point(134, 22);
            this.txt_duzenleARA.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_duzenleARA.Name = "txt_duzenleARA";
            this.txt_duzenleARA.Size = new System.Drawing.Size(112, 24);
            this.txt_duzenleARA.TabIndex = 14;
            this.txt_duzenleARA.TextChanged += new System.EventHandler(this.txt_duzenleARA_TextChanged);
            // 
            // dgw_duzenle
            // 
            this.dgw_duzenle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgw_duzenle.Location = new System.Drawing.Point(32, 52);
            this.dgw_duzenle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgw_duzenle.Name = "dgw_duzenle";
            this.dgw_duzenle.ReadOnly = true;
            this.dgw_duzenle.RowHeadersWidth = 51;
            this.dgw_duzenle.RowTemplate.Height = 24;
            this.dgw_duzenle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgw_duzenle.Size = new System.Drawing.Size(580, 420);
            this.dgw_duzenle.TabIndex = 0;
            this.dgw_duzenle.SelectionChanged += new System.EventHandler(this.dgw_duzenle_SelectionChanged);
            // 
            // tabPage_KtpBul
            // 
            this.tabPage_KtpBul.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_KtpBul.Controls.Add(this.label13);
            this.tabPage_KtpBul.Controls.Add(this.txt_ListeArama);
            this.tabPage_KtpBul.Controls.Add(this.dgw_Listele);
            this.tabPage_KtpBul.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabPage_KtpBul.Location = new System.Drawing.Point(4, 27);
            this.tabPage_KtpBul.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPage_KtpBul.Name = "tabPage_KtpBul";
            this.tabPage_KtpBul.Size = new System.Drawing.Size(648, 637);
            this.tabPage_KtpBul.TabIndex = 3;
            this.tabPage_KtpBul.Text = "Kitap Bul";
            this.tabPage_KtpBul.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label13.Location = new System.Drawing.Point(23, 33);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(86, 20);
            this.label13.TabIndex = 2;
            this.label13.Text = "Kitap Adı :";
            // 
            // txt_ListeArama
            // 
            this.txt_ListeArama.Location = new System.Drawing.Point(115, 33);
            this.txt_ListeArama.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_ListeArama.Name = "txt_ListeArama";
            this.txt_ListeArama.Size = new System.Drawing.Size(182, 22);
            this.txt_ListeArama.TabIndex = 1;
            this.txt_ListeArama.TextChanged += new System.EventHandler(this.txt_ListeArama_TextChanged);
            // 
            // dgw_Listele
            // 
            this.dgw_Listele.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgw_Listele.Location = new System.Drawing.Point(23, 70);
            this.dgw_Listele.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgw_Listele.Name = "dgw_Listele";
            this.dgw_Listele.RowHeadersWidth = 51;
            this.dgw_Listele.RowTemplate.Height = 24;
            this.dgw_Listele.Size = new System.Drawing.Size(603, 541);
            this.dgw_Listele.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(727, 724);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage_KtpEkle.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPage_KtpSil.ResumeLayout(false);
            this.tabPage_KtpSil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgw_Sil)).EndInit();
            this.tabPage_Duzenle.ResumeLayout(false);
            this.tabPage_Duzenle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgw_duzenle)).EndInit();
            this.tabPage_KtpBul.ResumeLayout(false);
            this.tabPage_KtpBul.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgw_Listele)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_KtpEkle;
        private System.Windows.Forms.TabPage tabPage_KtpSil;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_ekleKitapDili;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_ekleYazarAdi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_ekleSayfaSayisi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_ekleAD;
        private System.Windows.Forms.TabPage tabPage_Duzenle;
        private System.Windows.Forms.TabPage tabPage_KtpBul;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.DataGridView dgw_Sil;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_bul;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.ComboBox cmb_KitapTuru;
        private System.Windows.Forms.DataGridView dgw_duzenle;
        private System.Windows.Forms.TextBox txt_duzenleARA;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmb_KtpTuruDuzenle;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_KitapDiliDuzenle;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_YazarAdiDuzenle;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_SayfaSayisiDuzenle;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txt_KtpAdiDuzenle;
        private System.Windows.Forms.Button btn_DuzenlemeKaydet;
        private System.Windows.Forms.TextBox txt_ListeArama;
        private System.Windows.Forms.DataGridView dgw_Listele;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panel1;
    }
}

