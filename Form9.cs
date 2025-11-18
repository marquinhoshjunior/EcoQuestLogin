using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EcoQuestLogin
{
    public partial class Form9 : Form
    {

        static string serverName = "localhost";                                          //localhost
        static string port = "5432";                                                            //porta default
        static string userName = "postgres";                                               //nome do administrador
        static string password = "minhasenha";                                             //senha do administrador
        static string databaseName = "Fecip";                                       //nome do banco de dados
        NpgsqlConnection pgsqlConnection = null;


        static string connString =
    $"Host={serverName};Port={port};Username={userName};Password={password};Database={databaseName}";


        private void AtualizarPontos(int valor, string mensagem)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string sql = "UPDATE usuario SET pontos = pontos + @valor WHERE nome = @nome";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("valor", valor);
                        cmd.Parameters.AddWithValue("nome", BancoUsuarios.UsuarioLogado); // variável do usuário logado
                        cmd.ExecuteNonQuery();
                    }
                }

                // Mostrar mensagem de feedback
                MessageBox.Show(mensagem, "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar pontos: " + ex.Message);
            }
        }
        public Form9()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Reciclar é reaproveitar materiais (como plástico, vidro, papel e metal) para criar novos produtos, economizando recursos naturais e ajudando o meio ambiente", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form10 f10 = new Form10();
            f10.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Reciclar é reaproveitar materiais (como plástico, vidro, papel e metal) para criar novos produtos, economizando recursos naturais e ajudando o meio ambiente", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form10 f10 = new Form10();
            f10.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Reciclar é reaproveitar materiais (como plástico, vidro, papel e metal) para criar novos produtos, economizando recursos naturais e ajudando o meio ambiente", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form10 f10 = new Form10();
            f10.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }

        private void lblPontos_Click(object sender, EventArgs e)
        {

        }



        private void lblPontos_Click_1(object sender, EventArgs e)
        {

        }


        private void button6_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(+3, "Resposta correta! +3 ecopoints");



            Form10 f10 = new Form10();
            f10.Show();
            this.Hide();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Antes de jogar algo fora, pense bem! Alguns materiais podem ganhar uma nova vida e voltar a ser úteis de outra forma.");
        }
             
    }

}

        

