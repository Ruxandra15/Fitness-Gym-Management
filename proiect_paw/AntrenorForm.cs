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
    public partial class AntrenorForm: Form
    {
        private RezervareService _service;
        private Guid _antrenorId;
        private readonly Utilizator _utilizator;
        public AntrenorForm(Utilizator utilizator)
        {
            InitializeComponent();
            _service = new RezervareService();
            _utilizator = utilizator;
            _antrenorId = _utilizator.RefId.Value;

            rezervariAntrenorDataGridView.AutoGenerateColumns = false;
            AddTextBoxColumn("Data", "Data");
            AddTextBoxColumn("Ora", "Ora");
            AddTextBoxColumn("NumeClient", "Client");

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

            rezervariAntrenorDataGridView.Columns.Add(column);
        }

        private void LoadRezervari()
        {
            
            var rezervari = _service.GetRezervariByAntrenor(_antrenorId);

            rezervariAntrenorDataGridView.DataSource = rezervari;
        }

        private void logOutAntrenorbutton_Click(object sender, EventArgs e)
        {
            this.Close();

            var loginForm = new LogInForm();
            loginForm.ShowDialog();
        }

        private void parolaAntrenorButton_Click(object sender, EventArgs e)
        {
            var parolaForm = new ParolaForm(_utilizator);
            parolaForm.ShowDialog();
        }
    }
}
