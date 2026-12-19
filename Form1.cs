using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GorevYoneticisi
{
    public partial class Form1 : Form
    {
        private List<Gorev> gorevler = new List<Gorev>();
        private readonly string dosyaYolu = Path.Combine(Application.StartupPath, "gorevler.json");

        public Form1()
        {
            InitializeComponent();
            OlaylariBagla();
        }

        private void OlaylariBagla()
        {
            this.Load -= Form1_Load;
            this.Load += Form1_Load;

            btnEkle.Click -= btnEkle_Click;
            btnEkle.Click += btnEkle_Click;

            btnTamamla.Click -= btnTamamla_Click;
            btnTamamla.Click += btnTamamla_Click;

            btnSil.Click -= btnSil_Click;
            btnSil.Click += btnSil_Click;

            cmbFiltre.SelectedIndexChanged -= cmbFiltre_SelectedIndexChanged;
            cmbFiltre.SelectedIndexChanged += cmbFiltre_SelectedIndexChanged;

            lstGorevler.DoubleClick -= lstGorevler_DoubleClick;
            lstGorevler.DoubleClick += lstGorevler_DoubleClick;
        }
        private void lstGorevler_DoubleClick(object sender, EventArgs e)
        {
            btnTamamla_Click(sender, e);
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbOncelik.Items.Count == 0)
            {
                cmbOncelik.Items.AddRange(new object[] { "Düşük", "Orta", "Yüksek" });
                cmbOncelik.SelectedIndex = 1;
            }

            if (cmbFiltre.Items.Count == 0)
            {
                cmbFiltre.Items.AddRange(new object[] { "Tümü", "Bekleyenler", "Tamamlananlar" });
                cmbFiltre.SelectedIndex = 0;
            }

            GorevleriYukle();
            ListeyiYenile(); 
        }
        
        private void OzetiGuncelle()
        {
            if (lblOzet == null)
            {
                return;
            }

            int toplam = gorevler.Count;
            int tamamlanan = gorevler.Count(g => g.TamamlandiMi);
            int bekleyen = toplam - tamamlanan;

            lblOzet.Text = $"Toplam: {toplam}  |  Bekleyen: {bekleyen}  |  Tamamlanan: {tamamlanan}";
        }



        private void btnEkle_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            if (string.IsNullOrEmpty(baslik))
            {
                MessageBox.Show("Lütfen bir görev başlığı gir.", "Uyarı");
                return;
            }
          

            Gorev yeniGorev = new Gorev
            {
                Baslik = baslik,
                Oncelik = cmbOncelik.SelectedItem?.ToString() ?? "Orta",
                SonTarih = dtpSonTarih.Value.Date,
                TamamlandiMi = false
            };

            gorevler.Add(yeniGorev);
            txtBaslik.Clear();
            GorevleriKaydet();
            ListeyiYenile();
        }

        private void btnTamamla_Click(object sender, EventArgs e)
        {
            int index = lstGorevler.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Görev seçilmemiş.");
                return;
            }

            Gorev seciliGorev = lstGorevler.SelectedItem as Gorev;
            if (seciliGorev == null)
            {
                MessageBox.Show("Seçili satır Gorev değil: " + lstGorevler.SelectedItem?.GetType().Name);
                return;
            }

            seciliGorev.TamamlandiMi = !seciliGorev.TamamlandiMi;
            GorevleriKaydet();
            ListeyiYenile();

            if (index < lstGorevler.Items.Count)
            {
                lstGorevler.SelectedIndex = index;
            }
        }


        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!(lstGorevler.SelectedItem is Gorev seciliGorev))
            {
                MessageBox.Show("Lütfen silmek için bir görev seç.", "Uyarı");
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"\"{seciliGorev.Baslik}\" görevini silmek istediğine emin misin?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            gorevler.Remove(seciliGorev);
            GorevleriKaydet();
            ListeyiYenile();
        }


        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            string filtre = (cmbFiltre.SelectedItem?.ToString() ?? cmbFiltre.Text ?? "Tümü").Trim();
            List<Gorev> filtrelenen;

            if (filtre.Equals("Bekleyenler", StringComparison.OrdinalIgnoreCase))
            {
                filtrelenen = gorevler.Where(g => !g.TamamlandiMi).ToList();
            }
            else if (filtre.Equals("Tamamlananlar", StringComparison.OrdinalIgnoreCase))
            {
                filtrelenen = gorevler.Where(g => g.TamamlandiMi).ToList();
            }
            else
            {
                filtrelenen = gorevler.ToList();
            }

            lstGorevler.BeginUpdate();
            lstGorevler.DataSource = null;
            lstGorevler.Items.Clear();
            lstGorevler.DataSource = filtrelenen;
            lstGorevler.EndUpdate();
            OzetiGuncelle();

        }


        private void GorevleriKaydet()
        {
            string json = JsonConvert.SerializeObject(gorevler, Formatting.Indented);
            File.WriteAllText(dosyaYolu, json);
        }

        private void GorevleriYukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(dosyaYolu);
                gorevler = JsonConvert.DeserializeObject<List<Gorev>>(json) ?? new List<Gorev>();
            }
            catch
            {
                gorevler = new List<Gorev>();
            }
        }
    }
}
