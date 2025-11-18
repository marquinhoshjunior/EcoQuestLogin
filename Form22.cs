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
    public partial class Form22 : Form
    {

        static string serverName = "localhost";                                          //localhost
        static string port = "5432";                                                            //porta default
        static string userName = "postgres";                                               //nome do administrador
        static string password = "minhasenha";                                             //senha do administrador
        static string databaseName = "Fecip";                                       //nome do banco de dados
        NpgsqlConnection pgsqlConnection = null;


        static string connString =
    $"Host={serverName};Port={port};Username={userName};Password={password};Database={databaseName}";





        int ecopoints = 0;
        public Form22()
        {
            InitializeComponent();
        }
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
        private void button1_Click(object sender, EventArgs e) // correto
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(+5, "Resposta certa! +5 ecopoints");

            Form23 f23 = new Form23();
            f23.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = lblSaldo.ToString() + "EcoPoints";
        }

        private void button3_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Significa viver e produzir sem prejudicar o meio ambiente, garantindo que as próximas gerações também possam aproveitar os mesmos recursos naturais", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form23 f23 = new Form23();
            f23.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Significa viver e produzir sem prejudicar o meio ambiente, garantindo que as próximas gerações também possam aproveitar os mesmos recursos naturais", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form23 f23 = new Form23();
            f23.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Significa viver e produzir sem prejudicar o meio ambiente, garantindo que as próximas gerações também possam aproveitar os mesmos recursos naturais", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form23 f23 = new Form23();
            f23.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("É quando as pessoas usam os recursos da natureza com cuidado, pensando no presente e no futuro.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
