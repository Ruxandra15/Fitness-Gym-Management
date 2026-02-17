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
    public partial class AddClientForm: Form
    {
        private readonly ClientService _service;
        private Client clientDeEditat;
        public AddClientForm(Client _client=null)
        {
            InitializeComponent();
            _service = new ClientService();
            clientDeEditat = _client;

            addClientAbonamentComboBox.Items.AddRange(new string[] { "bronze", "silver", "gold" });
            addClientAbonamentComboBox.SelectedIndex = 0;

            if (clientDeEditat != null)
            {
                addClientNumeTextBox.Text = clientDeEditat.nume;
                addClientPrenumeTextBox.Text = clientDeEditat.prenume;
                addClientEmailTextBox.Text = clientDeEditat.email;
                addClientTelefonTextBox.Text = clientDeEditat.telefon;
                addClientAbonamentComboBox.SelectedItem = clientDeEditat.tipAbonament;
                saveClientButton.Text = "Salveaza modificarile";

            }
        }

        private void saveClientButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (clientDeEditat == null)
                {
                    var client = new Client
                    {
                        Id = Guid.NewGuid(),
                        nume = addClientNumeTextBox.Text.Trim(),
                        prenume = addClientPrenumeTextBox.Text.Trim(),
                        email = addClientEmailTextBox.Text.Trim(),
                        telefon = addClientTelefonTextBox.Text.Trim(),
                        tipAbonament = addClientAbonamentComboBox.SelectedItem.ToString()
                    };
                    _service.AddClient(client);

                    string parolaGenerata = GenereazaParolaRandom();
                    Utilizator utilizator = new Utilizator
                    {
                        Id = Guid.NewGuid(),
                        Username = client.email,
                        Parola = parolaGenerata, 
                        Rol = "Client",
                        RefId = client.Id
                    };
                    UtilizatorService utilizatorService = new UtilizatorService();
                    utilizatorService.AdaugaUtilizator(utilizator);

                    MessageBox.Show($"Client adăugat cu succes!\nCont creat cu:\nUsername: {client.email}\nParola: {parolaGenerata}", "Cont client");
                }
                else
                {
                    clientDeEditat.nume = addClientNumeTextBox.Text;
                    clientDeEditat.prenume = addClientPrenumeTextBox.Text;
                    clientDeEditat.email = addClientEmailTextBox.Text;
                    clientDeEditat.telefon = addClientTelefonTextBox.Text;
                    clientDeEditat.tipAbonament = addClientAbonamentComboBox.SelectedItem.ToString();

                    _service.Update(clientDeEditat);
                    MessageBox.Show("Client modificat!");
                }

               Close();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cancelAddClientButton_Click(object sender, EventArgs e)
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
