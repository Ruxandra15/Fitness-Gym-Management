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
    public partial class AddRezervareClientForm: Form
    {
        private readonly RezervareService _service;
        private readonly Guid _clientId; 
        private readonly AntrenorService _antrenorService = new AntrenorService();
        private Rezervare _rezervareDeEditat;

        public AddRezervareClientForm(Guid clientId, Rezervare rezervare = null)
        {
            InitializeComponent();
            _service = new RezervareService();
            _clientId = clientId;
            _rezervareDeEditat = rezervare;
            

            var antrenori = _antrenorService.GetAll();
            NumeAntrenorRezervarecomboBox.DataSource = antrenori;
            NumeAntrenorRezervarecomboBox.DisplayMember = "Nume";
            NumeAntrenorRezervarecomboBox.ValueMember = "Id";
           

            if (_rezervareDeEditat != null)
            {
                
                rezervareDateTimePicker.Value = _rezervareDeEditat.Data;
                oraRezervaredateTimePicker.Value = DateTime.Today.Add(_rezervareDeEditat.Ora);
                NumeAntrenorRezervarecomboBox.SelectedValue = _rezervareDeEditat.InstructorId;
                salvareRezervareButton.Text = "Salvează modificările";
            }
        }

        private void cancelRezervareButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void salvareRezervareButton_Click(object sender, EventArgs e)
        {

            try
            {
                if (_rezervareDeEditat == null)
                {
                    var rezervare = new Rezervare
                    {
                        Id = Guid.NewGuid(),
                        Data = rezervareDateTimePicker.Value.Date,
                        Ora = oraRezervaredateTimePicker.Value.TimeOfDay,
                        ClientId = _clientId,
                        InstructorId = (Guid)NumeAntrenorRezervarecomboBox.SelectedValue
                    };

                    _service.AddRezervare(rezervare);
                    MessageBox.Show("Rezervare adăugată cu succes!");
                }
                else
                {
                    
                    _rezervareDeEditat.Data = rezervareDateTimePicker.Value.Date;
                    _rezervareDeEditat.Ora = oraRezervaredateTimePicker.Value.TimeOfDay;
                    _rezervareDeEditat.InstructorId = (Guid)NumeAntrenorRezervarecomboBox.SelectedValue;

                    _service.UpdateRezervare(_rezervareDeEditat); 
                    MessageBox.Show("Modificările au fost salvate cu succes!");
                }

                Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
