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
    public partial class Form33 : Form
    {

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
        public Form33()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ecopoints += 10;
            lblSaldo.Text = ecopoints.ToString() + " EcoPoints";

            Form7 f7 = new Form7();
            f7.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-5, "Resposta errada! -5 ecopoints");
            MessageBox.Show("O desmatamento aproxima animais silvestres e mosquitos vetores das áreas urbanas, facilitando a transmissão de doenças como a leishmaniose, comum em regiões tropicais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form28 f28 = new Form28();
            f28.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-5, "Resposta errada! -5 ecopoints");
            MessageBox.Show("O desmatamento aproxima animais silvestres e mosquitos vetores das áreas urbanas, facilitando a transmissão de doenças como a leishmaniose, comum em regiões tropicais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form28 f28 = new Form28();
            f28.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-5, "Resposta errada! -5 ecopoints");
            MessageBox.Show("O desmatamento reduz a evaporação e as chuvas, deixando o solo mais seco e podendo causar secas e desequilíbrio no ciclo da água", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form28 f28 = new Form28();
            f28.Show();
            this.Hide();


        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("As árvores têm um papel importante em liberar vapor de água e manter a umidade do ar — sem elas, o clima muda bastante", "Quiz" ,MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
