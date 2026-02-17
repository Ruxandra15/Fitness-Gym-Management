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
    public partial class AntrenoriListForm: Form
    {
        private AntrenorService _service;
        public AntrenoriListForm()
        {
            InitializeComponent();
            _service = new AntrenorService();

            antrenoriListDataGridView.AutoGenerateColumns = false;

            AddTextBoxColumn("Nume", "Nume");
            AddTextBoxColumn("Prenume", "Prenume");
            AddTextBoxColumn("Specializare", "Specializare");
            AddTextBoxColumn("Varsta", "Varsta");
            AddTextBoxColumn("Email", "Email");
            AddTextBoxColumn("Telefon", "Telefon");
            AddButtonColumn("Editeaza", "Editează", "editColumn");
            AddButtonColumn("Sterge", "Șterge", "deleteColumn");

            LoadAntrenori();
        }


        private void AddTextBoxColumn(string propertyName, string headerText, int width = 100, bool isVisible = true)
        {
            var column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = propertyName;
            column.HeaderText = headerText;
            column.Width = width;
            column.Name = propertyName;
            column.Visible = isVisible;

           antrenoriListDataGridView.Columns.Add(column);
        }

        public void AddButtonColumn(string headerText, string buttonText, string columnName)
        {
            var column = new DataGridViewButtonColumn();
            column.HeaderText = headerText;
            column.Text = buttonText;
            column.UseColumnTextForButtonValue = true;
            column.Name = columnName;
            antrenoriListDataGridView.Columns.Add(column);
        }

        private void LoadAntrenori()
        {
            var antrenori = _service.GetAll();
            antrenoriListDataGridView.DataSource = antrenori;
        }

        private void adaugaAntrenorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var form = new AddAntrenorForm();
            form.ShowDialog();
            LoadAntrenori();
        }

        private void antrenoriListDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var antrenor = antrenoriListDataGridView.Rows[e.RowIndex].DataBoundItem as Antrenor;
            if (antrenor == null)
                return;

            var columnName = antrenoriListDataGridView.Columns[e.ColumnIndex].Name;

            if (columnName == "editColumn")
            {
                var form = new AddAntrenorForm(antrenor);
                form.ShowDialog();
                LoadAntrenori(); 
            }
            else if (columnName == "deleteColumn")
            {
                var confirm = MessageBox.Show("Ești sigur că vrei să ștergi acest antrenor?", "Confirmare", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    _service.DeleteAntrenor(antrenor.Id);
                    LoadAntrenori();
                    MessageBox.Show("Antrenor șters cu succes!");
                }
            }
        }
    }
}
