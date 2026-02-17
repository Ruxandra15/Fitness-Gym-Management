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
    public partial class LogInForm: Form
    {
        private readonly UtilizatorService _utilizatorService;
        public LogInForm()
        {
            InitializeComponent();
            RolComboBox.Items.Add("Client");
            RolComboBox.Items.Add("Antrenor");
            RolComboBox.Items.Add("Admin");
            
            _utilizatorService = new UtilizatorService();

        }

        private void logInbutton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text;
            string password = passwordTextBox.Text;
            string rolSelectat = RolComboBox.SelectedItem.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(rolSelectat))
            {
                MessageBox.Show("Completați toate câmpurile!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var utilizator = _utilizatorService.Login(username, password);

                if (utilizator == null)
                {
                    MessageBox.Show("Username sau parolă incorectă!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.Equals(utilizator.Rol, rolSelectat, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Rol incorect pentru acest utilizator!", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show($"Autentificare reușită ca {rolSelectat}!");

                
                if (rolSelectat == "Client")
                {
                    ClientForm clientForm = new ClientForm(utilizator);
                    clientForm.Show();
                }
                else if (rolSelectat == "Antrenor")
                {
                    AntrenorForm antrenorForm = new AntrenorForm(utilizator);
                    antrenorForm.Show();
                }
                else if (rolSelectat == "Admin")
                {
                    AdminForm adminForm = new AdminForm();
                    adminForm.Show();
                }

                this.Hide(); 
            }catch(Exception ex)
            {
                MessageBox.Show("Eroare la autentificare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
