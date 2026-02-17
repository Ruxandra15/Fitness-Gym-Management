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
    public partial class RezervariListForm: Form
    {
        private readonly RezervareService _service;
        public RezervariListForm()
        {
            InitializeComponent();
            _service = new RezervareService();

            rezervariListDataGridView.AutoGenerateColumns = false;
            AddTextBoxColumn("NumeClient", "Nume client");
            AddTextBoxColumn("NumeAntrenor", "Nume antrenor");
            AddTextBoxColumn("Data", "Data");
            AddTextBoxColumn("Ora", "Ora");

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

            rezervariListDataGridView.Columns.Add(column);
        }

        public void LoadRezervari()
        {
            var rezervari = _service.GetAllRezervariView();
            rezervariListDataGridView.DataSource = rezervari;
        }
    }
}
