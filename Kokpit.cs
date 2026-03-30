using ProjektNr4_Kotoyants_pl72109;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjektNr1_Gyrya_PL77551
{
    public partial class Kokpit : Form
    {
        public Kokpit ()
        {
            InitializeComponent();
        }

        private void ttAnimatorLaboratoryjny_Click(object sender, EventArgs e)
        {
            foreach (Form RefForm in Application.OpenForms)
            {
                if (RefForm is Laboratorium)
                {
                    this.Hide();
                    RefForm.Show();
                    return;
                }
            }

            // If not found → create new form
            Laboratorium lab = new Laboratorium();
            this.Hide();
            lab.Show();
        }

        private void btnAnimatorIndywidualny_Click(object sender, EventArgs e)
        {
            foreach (Form RefForm in Application.OpenForms)
            {
                if (RefForm is Indywidualny)
                {
                    this.Hide();
                    RefForm.Show();
                    return;
                }
            }

            // If not found → create new form
            Indywidualny indy = new Indywidualny();
            this.Hide();
            indy.Show();
        }
    }
}
