using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SinavSistem
{
    public partial class DersDuzenleme : Form
    {
        private List<Ogrenci> _ogrenciler;
        private List<Ders> _dersler;
        private string _bolum;
        private string connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=12345;";
        private string _baslangic;
        private string _bekleme;
        private bool _ayni;
        private string _sure;
        private DateTimePicker dtp = new DateTimePicker(); // global değişken (formun içine ekle)
        private Rectangle _dtpRectangle;

        public DersDuzenleme(List<Ders> dersler, List<Ogrenci> ogrenciler, string bolum, string baslangic, string bekleme, bool ayni, string sure)
        {
            InitializeComponent();
            _ogrenciler = ogrenciler;
            _dersler = dersler;
            _bolum = bolum;
            _baslangic = baslangic;
            _bekleme = bekleme;
            _ayni = ayni;
            _sure = sure;
        }

        private void DersDuzenleme_Load(object sender, EventArgs e)
        {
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

            // 🔹 Yeni: Sınav Tarihi + Saati tek bir DateTime olarak tutuluyor
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Sınav Tarihi ve Saati",
                DataPropertyName = "SinavZamani"
            });

            // --- Derslik combobox kolon ---
            var cbColumn = new DataGridViewComboBoxColumn
            {
                HeaderText = "Yer",
                Name = "Yer",
                DataSource = GetDersliklerForBolum(_bolum),
                DisplayMember = "Display",
                ValueMember = "Value",
                FlatStyle = FlatStyle.Flat
            };
            dataGridView1.Columns.Add(cbColumn);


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

            // --- ComboBox edit değişikliğini yakala ---
            dataGridView1.CurrentCellDirtyStateChanged += (s, ev) =>
            {
                if (dataGridView1.IsCurrentCellDirty)
                    dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            // --- 🔹 DateTimePicker hazırlığı ---
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd.MM.yyyy HH:mm";
            dtp.Visible = false;
            dtp.ValueChanged += new EventHandler(dtp_ValueChanged);
            dataGridView1.Controls.Add(dtp);

            // --- Hücreye tıklanınca DateTimePicker göster ---
            dataGridView1.CellClick += dataGridView1_CellClick;
        }
        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var ders = _dersler[e.RowIndex];
            var cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

            switch (cell.OwningColumn.DataPropertyName)
            {
                case "SinavVarMi":
                    ders.SinavVarMi = Convert.ToBoolean(cell.Value);
                    break;
                case "SinavSuresi":
                    if (int.TryParse(cell.Value?.ToString(), out int sure))
                        ders.SinavSuresi = sure;
                    break;
                case "SinavZamani":
                    if (DateTime.TryParse(cell.Value?.ToString(), out DateTime dt))
                        ders.SinavZamani = dt;
                    else
                        ders.SinavZamani = null;
                    break;
            }

            if (cell.OwningColumn.Name == "Yer")
            {
                ders.SinavYeri = cell.Value?.ToString() ?? "";
            }


            if (cell.OwningColumn.Name == "Yer")
            {
                ders.SinavYeri = cell.Value?.ToString() ?? "";
            }
        }

        // 🔹 Hücreye tıklanınca DateTimePicker göster
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 6) // "Sınav Tarihi ve Saati" sütunu
            {
                _dtpRectangle = dataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dtp.Size = new Size(_dtpRectangle.Width, _dtpRectangle.Height);
                dtp.Location = new Point(_dtpRectangle.X, _dtpRectangle.Y);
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

        // 🔹 DateTimePicker değeri değiştiğinde hücreye yaz
        private void dtp_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.CurrentCell.Value = dtp.Value;
            dtp.Visible = false;
        }

        private List<DerslikItem> GetDersliklerForBolum(string bolum)
        {
            var list = new List<DerslikItem>
            {
                new DerslikItem { Display = "", Value = "" }
            };

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = bolum.ToLower() == "admin"
                    ? "SELECT derslik_kodu, derslik_adi FROM derslik"
                    : "SELECT derslik_kodu, derslik_adi FROM derslik WHERE bolum_adi = @bolum";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    if (bolum.ToLower() != "admin")
                        cmd.Parameters.AddWithValue("@bolum", bolum);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string kod = reader["derslik_kodu"].ToString();
                            string ad = reader["derslik_adi"].ToString();
                            list.Add(new DerslikItem
                            {
                                Display = $"{kod} - {ad}",
                                Value = kod
                            });
                        }
                    }
                }
            }

            return list;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }


        public class DerslikItem
        {
            public string Display { get; set; }
            public string Value { get; set; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProgramGoruntuleme programGoruntulemeForm = new ProgramGoruntuleme(_dersler, _ogrenciler, _bolum, _baslangic, _bekleme, _ayni);
            programGoruntulemeForm.Show();
            this.Hide();
        }
    }
}
