
using System;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WebShop.WinForms
{
    public class MainForm : Form
    {
        private readonly DatabaseViewForm database =
            new DatabaseViewForm();

        private readonly DataGridView dataGridView =
            new DataGridView();

        private readonly TextBox txtKereses =
            new TextBox();

        private DataTable aktualisTabla;

        public MainForm()
        {
            AblakLetrehozasa();
        }

        private void AblakLetrehozasa()
        {
            Text = "WEBSHOP MANAGER";
            Size = new Size(700, 430);
            MinimumSize = new Size(700, 430);
            StartPosition = FormStartPosition.CenterScreen;


            TableLayoutPanel foPanel = new TableLayoutPanel();
            foPanel.Dock = DockStyle.Fill;
            foPanel.ColumnCount = 1;
            foPanel.RowCount = 4;

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            foPanel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            
            FlowLayoutPanel gombPanel = new FlowLayoutPanel();
            gombPanel.Dock = DockStyle.Fill;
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
                gomb.Width = 130;
                gomb.Height = 35;

                gomb.Click += (s, e) =>
                {
                    TablaMegjelenitese(tabla);
                };

                gombPanel.Controls.Add(gomb);
            }

            
            TableLayoutPanel keresesPanel =
                new TableLayoutPanel();

            keresesPanel.Dock = DockStyle.Fill;
            keresesPanel.ColumnCount = 2;
            keresesPanel.Padding = new Padding(10);

            keresesPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 65));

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

      
        private void TablaMegjelenitese(string tablaNev)
        {
            try
            {
                aktualisTabla = database.TablaLekerese(tablaNev);

                dataGridView.DataSource =
                    aktualisTabla.DefaultView;

                txtKereses.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hiba az adatok betoltesekor:\n" + ex.ToString(),
                    "Adatbazishiba",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1102, 444);
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }
    }
}
