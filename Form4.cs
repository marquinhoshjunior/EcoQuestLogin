using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EcoQuestLogin
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void sair_bt_Click(object sender, EventArgs e)
        {

            Form1 form1 = new Form1();  //fecha e volta para o form1 
            form1.Show();
            this.Close();

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            nome_txt.Text = "Olá, " + BancoUsuarios.UsuarioLogado + "!";



        }

        private void nome_txt_Click(object sender, EventArgs e)
        {
            
        }

        private void entrarquiz_bt_Click(object sender, EventArgs e)
        {
            Form8 form8 = new Form8();
            form8.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
        }
    }
}
