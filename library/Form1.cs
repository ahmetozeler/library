using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace library
{
    
    
    
    public partial class Form1 : Form
    {
        // bu kısımda public yani her yerden ulaşılabiri bir liste oluşturuyoruz

        BindingList<kitap> kitapListesi;
        public Form1()
        {
            InitializeComponent();
            kitapListesi = new BindingList<kitap>();

        }
        
        private void btn_ekle_Click(object sender, EventArgs e)
        {
            int sayfa;

            // girilen sayfa sayısının int a uygun olup oladığı yani sayı olup oladığı kontrol ediliyor
            if (!int.TryParse(txt_ekleSayfaSayisi.Text, out sayfa))
            {
                MessageBox.Show("Sayfa sayısı hatalı!");
                return;
            }

            // listeye yeni kitap ekliyoruz
            kitap k = new kitap()
            {
                KitapAdi = txt_ekleAD.Text,
                YazarAdi = txt_ekleYazarAdi.Text,
                KitapTuru = Convert.ToString(cmb_KitapTuru.SelectedItem),
                SayfaSayisi = sayfa,
                KitapDili = txt_ekleKitapDili.Text,
            };

            // ekleme işleminin gerçekleşiği kısım
            kitapListesi.Add(k);

            // ekleme sonrası textbox temizliği
            txt_ekleAD.Clear();
            txt_ekleKitapDili.Clear();
            txt_ekleSayfaSayisi.Clear();
            
            txt_ekleYazarAdi.Clear();

            MessageBox.Show("Kitap başarıyla eklendi", "İşlem başarılı");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // program açıldığı zaman datagridview verileri dolduruluyor
            dgw_Sil.DataSource = kitapListesi;
            dgw_duzenle.DataSource = kitapListesi;
            dgw_Listele.DataSource = kitapListesi;

            // 1. silme kısmındaki data grid görünüm ayarları

            dgw_Sil.BorderStyle = BorderStyle.None;
            dgw_Sil.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgw_Sil.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // satır ve sütün ayarları
            dgw_Sil.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgw_Sil.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // başlık ayarlamaları
            dgw_Sil.EnableHeadersVisualStyles = false;
            dgw_Sil.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgw_Sil.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgw_Sil.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgw_Sil.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgw_Sil.ColumnHeadersHeight = 40;

            // satır rengi ve font ayarlaması
            dgw_Sil.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgw_Sil.DefaultCellStyle.SelectionForeColor = Color.White;
            dgw_Sil.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // gri boşlukları kaldırmak için
            dgw_Sil.RowHeadersVisible = false;

            // seçim modu ayrlaması yani tıkladığın zmaan satırın tamammını seçmesi için
            dgw_Sil.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Sil.MultiSelect = false;

            // kullanıcının satır hücre boyutlarını değiştirmesini öönlemek için
            dgw_Sil.AllowUserToAddRows = false;
            dgw_Sil.AllowUserToResizeRows = false;

            


            // ikinci düzenleme alanındaki dgw görünüm ayarlamaları hepsi yukarıdakinin aynısı zaten

            
            dgw_duzenle.BorderStyle = BorderStyle.None;
            dgw_duzenle.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgw_duzenle.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

           
            dgw_duzenle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgw_duzenle.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            
            dgw_duzenle.EnableHeadersVisualStyles = false;
            dgw_duzenle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgw_duzenle.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgw_duzenle.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgw_duzenle.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgw_duzenle.ColumnHeadersHeight = 40;

            
            dgw_duzenle.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgw_duzenle.DefaultCellStyle.SelectionForeColor = Color.White;
            dgw_duzenle.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            
            dgw_duzenle.RowHeadersVisible = false;

            
            dgw_duzenle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_duzenle.MultiSelect = false;

            
            dgw_duzenle.AllowUserToAddRows = false;
            dgw_duzenle.AllowUserToResizeRows = false;

            // üçüncü görüntüleme ve listeleme alanındaki dgw görünüm ayarları

            
            dgw_Listele.BorderStyle = BorderStyle.None;
            dgw_Listele.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgw_Listele.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            
            dgw_Listele.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgw_Listele.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            
            dgw_Listele.EnableHeadersVisualStyles = false;
            dgw_Listele.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgw_Listele.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgw_Listele.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgw_Listele.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgw_Listele.ColumnHeadersHeight = 40;

            
            dgw_Listele.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgw_Listele.DefaultCellStyle.SelectionForeColor = Color.White;
            dgw_Listele.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            
            dgw_Listele.RowHeadersVisible = false;

            
            dgw_Listele.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Listele.MultiSelect = false;

            
            dgw_Listele.AllowUserToAddRows = false;
            dgw_Listele.AllowUserToResizeRows = false;
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            // silinecek satırın seçili olup olmadığı kontrolü
            if (dgw_Sil.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek satırı seçin", "Bir sorun oluştu");
                return;
            }
            int selectedRow = dgw_Sil.CurrentRow.Index;

            kitapListesi.RemoveAt(selectedRow);

            // silme işlemi sonrası dgw içerik güncellemesi
            dgw_Sil.DataSource = kitapListesi;
            dgw_duzenle.DataSource = kitapListesi;
            dgw_Listele.DataSource = kitapListesi;
        }

        private void txt_bul_TextChanged(object sender, EventArgs e)
        {
            
            // silme kısmındaki arama kısmı canlı olarak arama yapmak için
            string aranan = txt_bul.Text.ToLower();

            foreach (DataGridViewRow row in dgw_Sil.Rows)
            {
                if (row.DataBoundItem is kitap kitap)
                {
                    if (kitap.KitapAdi.ToLower().Contains(aranan))
                    {
                        row.Selected = true;
                        dgw_Sil.CurrentCell = row.Cells[0];
                        return;
                    }
                }
            }
        }

        private void txt_duzenleARA_TextChanged(object sender, EventArgs e)
        {
            // düzenleme alanı arama kısmı
            
            string aranan = txt_duzenleARA.Text.ToLower();

            foreach (DataGridViewRow row in dgw_duzenle.Rows)
            {
                if (row.DataBoundItem is kitap kitap)
                {
                    if (kitap.KitapAdi.ToLower().Contains(aranan))
                    {
                        row.Selected = true;
                        dgw_duzenle.CurrentCell = row.Cells[0];
                        return;
                    }
                }
            }
        }

        private void dgw_duzenle_SelectionChanged(object sender, EventArgs e)
        {
            // düzenleme alanındaki dgw de seçili satır değiştiği zaman alt kısımdaki düzenleme kısmına seçili kitap bilgilerini doldurmak için
            
            if (dgw_duzenle.CurrentRow == null) return;

            kitap k = (kitap)dgw_duzenle.CurrentRow.DataBoundItem;

            txt_KtpAdiDuzenle.Text = k.KitapAdi;
            cmb_KtpTuruDuzenle.Text = k.KitapTuru;
            txt_YazarAdiDuzenle.Text = k.YazarAdi;
            txt_SayfaSayisiDuzenle.Text = k.SayfaSayisi.ToString();
            txt_KitapDiliDuzenle.Text = k.KitapDili;
        }

            
        

        private void btn_DuzenlemeKaydet_Click(object sender, EventArgs e)
        {
            // düzenleme alanında satır seçilimi değil mi kontrolü
            if (dgw_duzenle.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir kitap seç");
                return;
            }

            // seçilmiş satırdaki nesneyi alıyoruz
            kitap seciliKitap = (kitap)dgw_duzenle.CurrentRow.DataBoundItem;

            // Nesneyi güncelle
            seciliKitap.KitapAdi = txt_KtpAdiDuzenle.Text;
            seciliKitap.KitapTuru = cmb_KtpTuruDuzenle.Text;
            seciliKitap.YazarAdi = txt_YazarAdiDuzenle.Text;
            
            //sayfa sayısı int veri tipi olduğu için dönüşüm ve kontrol

            int sayfa;
            if (int.TryParse(txt_SayfaSayisiDuzenle.Text, out sayfa))
                seciliKitap.SayfaSayisi = sayfa;

            seciliKitap.KitapDili = txt_KitapDiliDuzenle.Text;

            // DataGridView güncellemesi
            dgw_duzenle.Refresh();
            dgw_Sil.Refresh();
            dgw_Listele.Refresh();

            MessageBox.Show("Güncellendi");
        }

        private void txt_ListeArama_TextChanged(object sender, EventArgs e)
        {
            // listeleme kısmındaki arama 
            string aranan = txt_ListeArama.Text.ToLower();

            foreach (DataGridViewRow row in dgw_Listele.Rows)
            {
                if (row.DataBoundItem is kitap kitap)
                {
                    if (kitap.KitapAdi.ToLower().Contains(aranan))
                    {
                        row.Selected = true;
                        dgw_Listele.CurrentCell = row.Cells[0];
                        return;
                    }
                }
            }
        }

        
    }
    public class kitap
    {
        // burayı en başta oluşturdum veritabanı kullanmadığıımız için mecbur class oluşturdum ve list kullandım class kullanımı basit zaten iki video izlersen anlarsın
        
        public string KitapAdi { get; set; }
        public string KitapTuru { get; set; }
        public string YazarAdi { get; set; }
        public int SayfaSayisi { get; set; }
        public string KitapDili { get; set; }


    }

}
