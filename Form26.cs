using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EcoQuestLogin
{
    public partial class Form26 : Form
    {
        public Form26()
        {
            InitializeComponent();
        }
        static string serverName = "localhost";                                          //localhost
        static string port = "5432";                                                            //porta default
        static string userName = "postgres";                                               //nome do administrador
        static string password = "minhasenha";                                             //senha do administrador
        static string databaseName = "Fecip";                                       //nome do banco de dados
        NpgsqlConnection pgsqlConnection = null;
        private int ecopoints = 0;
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

        private void button1_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("É a busca por um equilíbrio entre o meio ambiente, a economia e a sociedade, garantindo qualidade de vida para as pessoas e preservando os recursos naturais", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form27 f27 = new Form27();
            f27.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("É a busca por um equilíbrio entre o meio ambiente, a economia e a sociedade, garantindo qualidade de vida para as pessoas e preservando os recursos naturais", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form27 f27 = new Form27();
            f27.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(+5, "Resposta correta, +5 ecopoints");

            Form27 f27 = new Form27();
            f27.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("É a busca por um equilíbrio entre o meio ambiente, a economia e a sociedade, garantindo qualidade de vida para as pessoas e preservando os recursos naturais", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form27 f27 = new Form27();
            f27.Show();
            this.Hide();
        }

        private void lblPontos_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = ecopoints.ToString() + " EcoPoints";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tem a ver com cuidar do planeta hoje sem prejudicar quem vai viver nele amanhã!", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
