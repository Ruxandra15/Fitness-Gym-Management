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
    public partial class ParolaForm: Form
    {
        private readonly Utilizator _utilizator;
        private readonly UtilizatorService _utilizatorService;
        public ParolaForm(Utilizator utilizator)
        {
            InitializeComponent();
            _utilizator = utilizator;
            _utilizatorService = new UtilizatorService();

            parolaVecheTextBox.Text = _utilizator.Parola;
            parolaVecheTextBox.ReadOnly = true;
        }

        private void salvareParolaButton_Click(object sender, EventArgs e)
        {
            string parolaNoua = parolaNouaTextBox.Text.Trim();
            string confirmaParola = confirmaParolaNouaTextBox.Text.Trim();

            if (string.IsNullOrEmpty(parolaNoua) || string.IsNullOrEmpty(confirmaParola))
            {
                MessageBox.Show("Introduceți și confirmați noua parolă.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (parolaNoua != confirmaParola)
            {
                MessageBox.Show("Parolele nu coincid.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (parolaNoua == _utilizator.Parola)
            {
                MessageBox.Show("Noua parolă trebuie să fie diferită de parola veche.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _utilizator.Parola = parolaNoua;
                _utilizatorService.UpdateParola(_utilizator);
                MessageBox.Show("Parola a fost actualizată cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la actualizarea parolei: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
