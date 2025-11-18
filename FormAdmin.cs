using EcoQuestLogin;
using System;
using System.Windows.Forms;

namespace EcoQuestAdmin
{
    public partial class FormAdmin : Form
    {
      
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            Form34 f34 = new Form34();
            f34.Show();
        }


        

        private void btnMateriais_Click(object sender, EventArgs e)
        {
            Form35 f35 = new Form35();
            f35.Show();
        }

        private void btnRelatorios_Click(object sender, EventArgs e)
        {

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {

        }
    }
}
