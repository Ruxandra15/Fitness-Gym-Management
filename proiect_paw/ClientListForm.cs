using proiect_paw.Models;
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
    public partial class ClientListForm: Form
    {
        private ClientService _clientService;
        public ClientListForm()
        {
            InitializeComponent();
            _clientService = new ClientService();

            clientListDataGridView.AutoGenerateColumns = false;

            AddTextBoxColumn("nume", "Nume");
            AddTextBoxColumn("prenume", "Prenume");
            AddTextBoxColumn("email", "Email");
            AddTextBoxColumn("telefon", "Telefon");
            AddTextBoxColumn("tipAbonament", "Tip Abonament");
            AddButtonColumn("Editeaza", "Editează", "editColumn");
            AddButtonColumn("Sterge", "Șterge", "deleteColumn");

            LoadClienti();
        }

        private void AddTextBoxColumn(string propertyName, string headerText, int width = 100, bool isVisible = true)
        {
            var column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = propertyName;
            column.HeaderText = headerText;
            column.Width = width;
            column.Name = propertyName;
            column.Visible = isVisible;

           clientListDataGridView.Columns.Add(column);
        }

        public void AddButtonColumn(string headerText, string buttonText, string columnName)
        {
            var column = new DataGridViewButtonColumn();
            column.HeaderText = headerText;
            column.Text = buttonText;
            column.UseColumnTextForButtonValue = true;
            column.Name = columnName;
           clientListDataGridView.Columns.Add(column);
        }

        private void LoadClienti()
        {
            var clienti = _clientService.GetAllClients();
            clientListDataGridView.DataSource = clienti;
        }

        private void adaugaClientToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var form = new AddClientForm();
            form.ShowDialog();
            LoadClienti(); 
        }

        private void clientListDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var client = clientListDataGridView.Rows[e.RowIndex].DataBoundItem as Client;
            if (client == null)
                return;

            var columnName = clientListDataGridView.Columns[e.ColumnIndex].Name;

            if (columnName == "editColumn")
            {
                var form = new AddClientForm(client);
                form.ShowDialog();
                LoadClienti(); 
            }
            else if (columnName == "deleteColumn")
            {
                var confirm = MessageBox.Show("Ești sigur că vrei să ștergi acest client?", "Confirmare", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    _clientService.DeleteClient(client.Id);
                    LoadClienti();
                    MessageBox.Show("Client șters cu succes!");
                }
            }
        }
    }
}
