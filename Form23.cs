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
    public partial class Form23 : Form
    {
        public Form23()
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

        private void button3_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("A sigla representa objetivos globais que buscam acabar com a pobreza, proteger o meio ambiente e garantir qualidade de vida para todas as pessoas", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form24 f24 = new Form24();
            f24.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(+5, "Resposta correta, +5 ecopoints");


            Form24 f24 = new Form24();
            f24.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("A sigla representa objetivos globais que buscam acabar com a pobreza, proteger o meio ambiente e garantir qualidade de vida para todas as pessoas", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form24 f24 = new Form24();
            f24.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("A sigla representa objetivos globais que buscam acabar com a pobreza, proteger o meio ambiente e garantir qualidade de vida para todas as pessoas", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form24 f24 = new Form24();
            f24.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = lblSaldo.ToString() + "EcoPoints";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("É um conjunto de metas criadas pela ONU para tornar o mundo mais justo, saudável e equilibrado até 2030", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

