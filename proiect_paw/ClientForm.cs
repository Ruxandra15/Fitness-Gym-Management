using proiect_paw.Models;
using proiect_paw.Repository;
using proiect_paw.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proiect_paw
{
    public partial class ClientForm: Form
    {
        private readonly RezervareService _service;
        private Guid _clientId;
        private readonly Utilizator _utilizator;

        public ClientForm(Utilizator utilizator)
        {
            InitializeComponent();

            _utilizator = utilizator;
            _clientId = _utilizator.RefId.Value;
            _service = new RezervareService();
            RezervariClientDataGridView.AutoGenerateColumns = false;
            AddTextBoxColumn("Data", "Data");
            AddTextBoxColumn("Ora", "Ora");
            AddTextBoxColumn("NumeAntrenor", "Antrenor");
            AddButtonColumn("Editeaza", "Editează", "editColumn");
            AddButtonColumn("Sterge", "Șterge", "deleteColumn");

            LoadRezervari(); 
        }

        private void AddTextBoxColumn(string propertyName, string headerText, int width = 100, bool isVisible = true)
        {
            var column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = propertyName;
            column.HeaderText = headerText;
            column.Width = width;
            column.Name = propertyName;
            column.Visible = isVisible;

            RezervariClientDataGridView.Columns.Add(column);
        }

        public void AddButtonColumn(string headerText,string buttonText,string columnName)
        {
            var column = new DataGridViewButtonColumn();
            column.HeaderText = headerText;
            column.Text = buttonText;
            column.UseColumnTextForButtonValue = true;
            column.Name = columnName;
            RezervariClientDataGridView.Columns.Add(column);
        }


        private void LoadRezervari()
        {
            RezervariClientDataGridView.DataSource = _service.GetRezervariByClient(_clientId);

        }

        private void rezervariClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new AddRezervareClientForm(_clientId); 
            form.ShowDialog();
            LoadRezervari();
        }

        private void RezervariClientDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var rezervare = RezervariClientDataGridView.Rows[e.RowIndex].DataBoundItem as Rezervare;
            if (rezervare == null) return;

            var columnName = RezervariClientDataGridView.Columns[e.ColumnIndex].Name;
            if (columnName == "editColumn"){
                    
                 var editForm = new AddRezervareClientForm(_clientId, rezervare); 
                 editForm.ShowDialog();
                 LoadRezervari(); 
            }
            else if (columnName == "deleteColumn")
            {
                var confirm = MessageBox.Show("Ești sigur că vrei să ștergi această rezervare?", "Confirmare", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        _service.DeleteRezervare(rezervare.Id); 
                        LoadRezervari(); 
                        MessageBox.Show("Rezervarea a fost ștearsă cu succes.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void logOutClientButton_Click(object sender, EventArgs e)
        {
            this.Close();

            var loginForm = new LogInForm();
            loginForm.ShowDialog();
        }

        private void parolaClientButton_Click(object sender, EventArgs e)
        {
            var parolaForm = new ParolaForm(_utilizator);
            parolaForm.ShowDialog();
        }
    }
}
