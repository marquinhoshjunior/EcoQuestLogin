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
    public partial class Form21 : Form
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
        public Form21()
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
        private void button3_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Esse bioma é um dos mais desmatados do país, por causa da expansão da agricultura, pecuária e queimadas, o que ameaça diversas espécies de plantas e animais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form22 f22 = new Form22();
            f22.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Esse bioma é um dos mais desmatados do país, por causa da expansão da agricultura, pecuária e queimadas, o que ameaça diversas espécies de plantas e animais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form22 f22 = new Form22();
            f22.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)  // correto
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(+5, "Resposta correta! +5 ecopoints");
            MessageBox.Show("Resposta correta! +3 ecopoints", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);


            Form22 f22 = new Form22();
            f22.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Esse bioma é um dos mais desmatados do país, por causa da expansão da agricultura, pecuária e queimadas, o que ameaça diversas espécies de plantas e animais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form22 f22 = new Form22();
            f22.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form21_Load(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Esse bioma tem árvores retorcidas, gramas resistentes ao fogo e ocupa grande parte do centro do Brasil.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
