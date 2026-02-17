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
    public partial class AddAntrenorForm: Form
    {
        private readonly AntrenorService _service;
        private Antrenor antrenorDeEditat;
        public AddAntrenorForm(Antrenor _antrenor=null)
        {
            InitializeComponent();
            _service = new AntrenorService();
            antrenorDeEditat = _antrenor;

            if (antrenorDeEditat != null)
            {
                addAntrenorNumeTextBox.Text = antrenorDeEditat.Nume;
                addAntrenorPrenumeTextBox.Text = antrenorDeEditat.Prenume;
                addAntrenorSpecializareTextBox.Text = antrenorDeEditat.Specializare;
                addAntrenorVarstaNumericUpDown.Value = antrenorDeEditat.Varsta;
                addAntrenorEmailTextBox.Text = antrenorDeEditat.Email;
                addAntrenorTelefonTextBox.Text = antrenorDeEditat.Telefon;

                saveAntrenorButton.Text = "Salveaza modificarile";
            }
        }

        private void saveAntrenorButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (antrenorDeEditat == null)
                {
                    var antrenor = new Antrenor
                    {
                        Id = Guid.NewGuid(),
                        Nume = addAntrenorNumeTextBox.Text.Trim(),
                        Prenume = addAntrenorPrenumeTextBox.Text.Trim(),
                        Specializare = addAntrenorSpecializareTextBox.Text.Trim(),
                        Varsta =(int)addAntrenorVarstaNumericUpDown.Value,
                        Email = addAntrenorEmailTextBox.Text.Trim(),
                        Telefon = addAntrenorTelefonTextBox.Text.Trim()


                    };
                    _service.Add(antrenor);
                    string parolaGenerata = GenereazaParolaRandom();
                    Utilizator utilizator = new Utilizator
                    {
                        Id = Guid.NewGuid(),
                        Username = antrenor.Email,
                        Parola = parolaGenerata, 
                        Rol = "Antrenor",
                        RefId = antrenor.Id
                    };
                    UtilizatorService utilizatorService = new UtilizatorService();
                    utilizatorService.AdaugaUtilizator(utilizator);

                    MessageBox.Show($"Antrenor adăugat cu succes!\nCont creat cu:\nUsername: {antrenor.Email}\nParola: {parolaGenerata}", "Cont antrenor");
                }
                else
                {
                    antrenorDeEditat.Nume = addAntrenorNumeTextBox.Text;
                    antrenorDeEditat.Prenume = addAntrenorPrenumeTextBox.Text;
                    antrenorDeEditat.Specializare = addAntrenorSpecializareTextBox.Text;
                    antrenorDeEditat.Varsta =(int) addAntrenorVarstaNumericUpDown.Value;
                    antrenorDeEditat.Email = addAntrenorEmailTextBox.Text;
                    antrenorDeEditat.Telefon = addAntrenorTelefonTextBox.Text;

                    _service.Update(antrenorDeEditat);
                    MessageBox.Show("Antrenor modificat!");
                }
                    Close();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void cancelAddAntrenorButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string GenereazaParolaRandom(int lungime = 8)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, lungime)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
