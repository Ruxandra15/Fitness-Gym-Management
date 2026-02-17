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
    public partial class AdminForm: Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void listaClientiButton_Click(object sender, EventArgs e)
        {
            var form = new ClientListForm(); 
            form.ShowDialog();
        }

        private void listaRezervariButton_Click(object sender, EventArgs e)
        {
            var form = new RezervariListForm(); 
            form.Show();
        }

        private void listaAntrenoriButton_Click(object sender, EventArgs e)
        {
            var form = new AntrenoriListForm(); 
            form.ShowDialog();
        }

        private void adminLogoutButton_Click(object sender, EventArgs e)
        {
            this.Close();

            var loginForm = new LogInForm();
            loginForm.ShowDialog();
        }
    }
}
