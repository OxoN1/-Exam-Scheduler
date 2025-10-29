using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class DersDuzenleme : Form
    {
        private List<Ogrenci> _ogrenciler;
        private List<Ders> _dersler;
        private string _bolum;
        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=freddyk123;";
        private string _baslangic;
        private string _bekleme;
        private bool _ayni;
        private string _sure;
        private string _bitis;
        private string _sinavTur; // Yeni alan
        private List<DayOfWeek> _secilenGunler; // Seçilen günler
        private DateTimePicker dtp = new DateTimePicker(); // global değişken
        private Rectangle _dtpRectangle;
        private DateTime _programBaslangicTarihi;
        private DateTime _programBitisTarihi;

        // Yapıcıya sinavTur, secilenGunler ve program başlangıç/bitiş tarihleri eklendi
        public DersDuzenleme(List<Ders> dersler, List<Ogrenci> ogrenciler, string bolum, string baslangic, string bekleme, bool ayni, string sure, string bitis, string sinavTur, List<DayOfWeek> secilenGunler, DateTime programBaslangicTarihi, DateTime programBitisTarihi)
        {
            InitializeComponent();
            _ogrenciler = ogrenciler;
            _dersler = dersler;
            _bolum = bolum;
            _baslangic = baslangic;
            _bekleme = bekleme;
            _ayni = ayni;
            _sure = sure;
            _bitis = bitis;
            _sinavTur = sinavTur;
            _secilenGunler = secilenGunler;
            _programBaslangicTarihi = programBaslangicTarihi;
            _programBitisTarihi = programBitisTarihi;
        }

        private void DersDuzenleme_Load(object sender, EventArgs e)
        {
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            // --- Ders bilgileri kolonları ---
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sınıf", DataPropertyName = "Sinif", ReadOnly = true });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kod", DataPropertyName = "Kod", ReadOnly = true });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ad", DataPropertyName = "Ad", ReadOnly = true });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Öğretim Elemanı", DataPropertyName = "OgretimElemani", ReadOnly = true });

            // --- Sınav bilgileri ---
            dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Sınav Var mı?", DataPropertyName = "SinavVarMi" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Süre (dk)", DataPropertyName = "SinavSuresi" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sınav Tarihi ve Saati", DataPropertyName = "SinavZamani" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Derslik(ler)", DataPropertyName = "SinavYeri" });

            // 🔹 Listeleme algoritması için veritabanından derslikleri ListBox1'e ekle
            listBox1.Items.Clear();
            var derslikler = GetDersliklerForBolum(_bolum);
            foreach (var d in derslikler)
            {
                listBox1.Items.Add($"{d.DerslikKodu} - {d.DerslikAdi}");
            }


            // DataGridView'e dersleri yükle
            foreach (var ders in _dersler)
            {
                int rowIndex = dataGridView1.Rows.Add(
                    ders.Sinif,
                    ders.Kod,
                    ders.Ad,
                    ders.OgretimElemani,
                    ders.SinavVarMi,
                    ders.SinavSuresi ?? int.Parse(_sure),
                    ders.SinavZamani == DateTime.MinValue ? (DateTime?)null : ders.SinavZamani,
                    ders.SinavYeri
                );
            }

            // --- Hücre değişikliklerini dinle ---
            dataGridView1.CellValueChanged += DataGridView1_CellValueChanged;

            // --- Hücreye tıklanınca DateTimePicker göster ---
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd.MM.yyyy HH:mm";
            dtp.Visible = false;
            dtp.ValueChanged += new EventHandler(dtp_ValueChanged);
            dataGridView1.Controls.Add(dtp);
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var ders = _dersler[e.RowIndex];
            var columnName = dataGridView1.Columns[e.ColumnIndex].HeaderText;
            var cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

            switch (columnName)
            {
                case "Sınav Var mı?":
                    ders.SinavVarMi = Convert.ToBoolean(cell.Value ?? false);
                    break;

                case "Süre (dk)":
                    if (int.TryParse(cell.Value?.ToString(), out int sure))
                        ders.SinavSuresi = sure;
                    break;

                case "Sınav Tarihi ve Saati":
                    if (DateTime.TryParse(cell.Value?.ToString(), out DateTime tarih))
                        ders.SinavZamani = tarih;
                    break;

                case "Derslik(ler)":
                    ders.SinavYeri = cell.Value?.ToString() ?? "";
                    break;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 6) // "Sınav Tarihi ve Saati"
            {
                var rect = dataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp.Size = new Size(rect.Width, rect.Height);
                dtp.Location = new Point(rect.X, rect.Y);
                dtp.Visible = true;

                if (dataGridView1.CurrentCell.Value != null &&
                    DateTime.TryParse(dataGridView1.CurrentCell.Value.ToString(), out DateTime dt))
                {
                    dtp.Value = dt;
                }
                else
                {
                    dtp.Value = DateTime.Now;
                }
            }
            else
            {
                dtp.Visible = false;
            }
        }

        private void dtp_ValueChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell == null) return;

            int rowIndex = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.CurrentCell.Value = dtp.Value;
            _dersler[rowIndex].SinavZamani = dtp.Value;

            dtp.Visible = false;
        }



        private List<Derslik> GetDersliklerForBolum(string bolum)
        {
            var list = new List<Derslik>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = bolum.ToLower() == "admin"
                    ? "SELECT bolum_adi, derslik_kodu, derslik_adi FROM derslik"
                    : "SELECT bolum_adi, derslik_kodu, derslik_adi FROM derslik WHERE bolum_adi = @bolum";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    if (bolum.ToLower() != "admin")
                        cmd.Parameters.AddWithValue("@bolum", bolum);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Derslik
                            {
                                BolumAdi = reader["bolum_adi"].ToString(),
                                DerslikKodu = reader["derslik_kodu"].ToString(),
                                DerslikAdi = reader["derslik_adi"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }


        public class DerslikItem
        {
            public string Display { get; set; }
            public string Value { get; set; }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            // ProgramGoruntuleme yapıcı şimdi sinavTur ve secilenGunler parametresini bekliyor
            ProgramGoruntuleme programGoruntulemeForm =
                new ProgramGoruntuleme(_dersler, _ogrenciler, _bolum, _baslangic, _bekleme, _ayni, _bitis, _sinavTur, _secilenGunler, _programBaslangicTarihi, _programBitisTarihi);
            programGoruntulemeForm.Show();
            this.Hide();
        }
        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView1_CellValueChanged(sender, e);
        }


    }
}
