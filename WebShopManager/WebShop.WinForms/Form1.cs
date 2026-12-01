
using System;
using System.Data;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace WebShop.WinForms
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            "Server=localhost;Port=3307;Database=webshopdb;Uid=root;Pwd=;";

        private readonly DataGridView dataGridView = new DataGridView();
        private readonly TextBox txtKereses = new TextBox();

        private DataTable aktualisTabla;

       
        private readonly Dictionary<string, List<object[]>> cache =
            new Dictionary<string, List<object[]>>();

        
        private readonly Dictionary<string, List<(string Nev, Type Tipus)>> cacheOszlopok =
            new Dictionary<string, List<(string Nev, Type Tipus)>>();

        public Form1()
        {
            InitializeComponent();

            AblakLetrehozasa();
            TablaBetoltese("Categories");
        }

        private void AblakLetrehozasa()
        {
            Text = "WEBSHOP MANAGER";
            Size = new Size(1100, 700);
            MinimumSize = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;

            TableLayoutPanel foPanel = new TableLayoutPanel();
            foPanel.Dock = DockStyle.Fill;
            foPanel.RowCount = 4;
            foPanel.ColumnCount = 1;

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

          
            FlowLayoutPanel gombPanel = new FlowLayoutPanel();
            gombPanel.Dock = DockStyle.Fill;
            gombPanel.Padding = new Padding(5);
            gombPanel.WrapContents = false;

            string[] tablak =
            {
                "Categories",
                "Products",
                "Customers",
                "Orders",
                "OrderItems"
            };

            foreach (string tabla in tablak)
            {
                Button gomb = new Button();

                gomb.Text = tabla;
                gomb.Width = 180;
                gomb.Height = 38;

                gomb.Click += (s, e) =>
                {
                    TablaBetoltese(tabla);
                };

                gombPanel.Controls.Add(gomb);
            }

            TableLayoutPanel keresesPanel =
                new TableLayoutPanel();

            keresesPanel.Dock = DockStyle.Fill;
            keresesPanel.ColumnCount = 2;
            keresesPanel.Padding = new Padding(10);

            keresesPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 70));

            keresesPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            Label lblKereses = new Label();

            lblKereses.Text = "Kereses:";
            lblKereses.Dock = DockStyle.Fill;
            lblKereses.TextAlign = ContentAlignment.MiddleLeft;

            txtKereses.Dock = DockStyle.Fill;
            txtKereses.TextChanged += (s, e) => Szures();

            keresesPanel.Controls.Add(lblKereses, 0, 0);
            keresesPanel.Controls.Add(txtKereses, 1, 0);

            
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;

            dataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView.MultiSelect = false;
            dataGridView.BackgroundColor = Color.White;

           
            Panel alsoPanel = new Panel();
            alsoPanel.Dock = DockStyle.Fill;

            Button btnKilepes = new Button();

            btnKilepes.Text = "Kilepes";
            btnKilepes.Width = 100;
            btnKilepes.Height = 35;

            btnKilepes.Click += (s, e) =>
            {
                Application.Exit();
            };

            alsoPanel.Controls.Add(btnKilepes);

            alsoPanel.Resize += (s, e) =>
            {
                btnKilepes.Location = new Point(
                    alsoPanel.ClientSize.Width - btnKilepes.Width - 15,
                    8
                );
            };

         
            foPanel.Controls.Add(gombPanel, 0, 0);
            foPanel.Controls.Add(keresesPanel, 0, 1);
            foPanel.Controls.Add(dataGridView, 0, 2);
            foPanel.Controls.Add(alsoPanel, 0, 3);

            Controls.Add(foPanel);
        }

        
        private void TablaBetoltese(string tablaNev)
        {
            string[] engedelyezettTablak =
            {
                "Categories",
                "Products",
                "Customers",
                "Orders",
                "OrderItems"
            };

            if (!engedelyezettTablak.Contains(tablaNev))
                return;

            try
            {
               
                if (!cache.ContainsKey(tablaNev))
                {
                    AdatokLekerese(tablaNev);
                }

               
                DataTable tabla = new DataTable();

                foreach (var oszlop in cacheOszlopok[tablaNev])
                {
                    tabla.Columns.Add(oszlop.Nev, oszlop.Tipus);
                }

                foreach (object[] rekord in cache[tablaNev])
                {
                    tabla.Rows.Add(rekord);
                }

                aktualisTabla = tabla;

                dataGridView.DataSource = aktualisTabla.DefaultView;

                txtKereses.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hiba az adatok betoltesekor:\n" + ex.Message,
                    "Adatbazishiba",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

       
        private void AdatokLekerese(string tablaNev)
        {
            using (MySqlConnection connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                string sql = $"SELECT * FROM `{tablaNev}`";

                using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    List<object[]> rekordok = new List<object[]>();

                    List<(string Nev, Type Tipus)> oszlopok =
                        new List<(string Nev, Type Tipus)>();

                    
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        oszlopok.Add((
                            reader.GetName(i),
                            reader.GetFieldType(i)
                        ));
                    }

                   
                    while (reader.Read())
                    {
                        object[] rekord = new object[reader.FieldCount];

                        reader.GetValues(rekord);

                        rekordok.Add(rekord);
                    }

                    cache[tablaNev] = rekordok;
                    cacheOszlopok[tablaNev] = oszlopok;
                }
            }
        }

        private void Szures()
        {
            if (aktualisTabla == null)
                return;

            string keresettSzoveg = txtKereses.Text.Trim();

            if (string.IsNullOrEmpty(keresettSzoveg))
            {
                aktualisTabla.DefaultView.RowFilter = "";
                return;
            }

            string biztonsagosSzoveg =
                keresettSzoveg.Replace("'", "''");

            string[] feltetelek = aktualisTabla.Columns
                .Cast<DataColumn>()
                .Select(oszlop =>
                    $"CONVERT([{oszlop.ColumnName}], 'System.String') LIKE '%{biztonsagosSzoveg}%'")
                .ToArray();

            aktualisTabla.DefaultView.RowFilter =
                string.Join(" OR ", feltetelek);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
