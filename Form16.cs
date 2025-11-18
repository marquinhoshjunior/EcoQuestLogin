using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EcoQuestLogin
{
    public partial class Form16 : Form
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

        public Form16()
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
            AtualizarPontos(+3, "Resposta correta, +3 ecopoints");


            Form17 f17 = new Form17();
            f17.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("A queima libera fumaça e gases poluentes, que aumentam o aquecimento global e fazem mal à saúde das pessoas e dos animais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);




            Form17 f17 = new Form17();
            f17.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("A queima libera fumaça e gases poluentes, que aumentam o aquecimento global e fazem mal à saúde das pessoas e dos animais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form17 f17 = new Form17();
            f17.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-2, "Resposta errada! -2 ecopoints");
            MessageBox.Show("A queima libera fumaça e gases poluentes, que aumentam o aquecimento global e fazem mal à saúde das pessoas e dos animais.", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form17 f17 = new Form17();
            f17.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Quando queimamos muito lixo ou árvores, algo muito importante para o ar que respiramos é prejudicado, e a temperatura do planeta pode aumentar", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information  );
        }
    }
}
