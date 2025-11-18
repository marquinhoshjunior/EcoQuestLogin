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
    public partial class Form12 : Form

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
        public Form12()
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
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ecopoints -= 2;
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(0, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Ele ensina como diminuir o lixo, economizar recursos e aproveitar melhor o que usamos no dia a dia, contribuindo para um mundo mais sustentável.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);



            Form13 f13 = new Form13();
            f13.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(+3, "Resposta certa +3 ecopoints");



            Form13 f13 = new Form13();
            f13.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Ele ensina como diminuir o lixo, economizar recursos e aproveitar melhor o que usamos no dia a dia, contribuindo para um mundo mais sustentável.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);




            Form13 f13 = new Form13();
            f13.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("Ele ensina como diminuir o lixo, economizar recursos e aproveitar melhor o que usamos no dia a dia, contribuindo para um mundo mais sustentável.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);




            Form13 f13 = new Form13();
            f13.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Esse símbolo representa três atitudes importantes que ajudam a cuidar do planeta — e todas elas começam com a mesma letra");
        }
    }
}
