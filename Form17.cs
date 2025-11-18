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
    public partial class Form17 : Form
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
        public Form17()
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
        private void button4_Click(object sender, EventArgs e)
        {
            ecopoints -= 2;
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Esses gases formam uma “capa” ao redor da Terra, impedindo o calor de sair e fazendo a temperatura do planeta subir cada vez mais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);



            Form18 f18 = new Form18();
            f18.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e) //coreto
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(0, "Resposta certa! +3 ecopoints");


            Form18 f18 = new Form18();
            f18.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Esses gases formam uma “capa” ao redor da Terra, impedindo o calor de sair e fazendo a temperatura do planeta subir cada vez mais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);




            Form18 f18 = new Form18();
            f18.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Esses gases formam uma “capa” ao redor da Terra, impedindo o calor de sair e fazendo a temperatura do planeta subir cada vez mais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);




            Form18 f18 = new Form18();
            f18.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblPontos_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ela está ligada à poluição do ar e ao excesso de gases liberados por carros, fábricas e queimadas.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
