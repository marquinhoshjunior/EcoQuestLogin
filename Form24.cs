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
    public partial class Form24 : Form
    {
        // private Ecopoints _meusEcopoints = new Ecopoints();
        //rivate int ecopoints = 0;
        public Form24()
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
            AtualizarPontos(+5, "Resposta correta, +5 ecopoints");

            Form25 f25 = new Form25();
            f25.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Economizar energia ajuda a reduzir o gasto de eletricidade, diminuir a poluição e preservar os recursos naturais usados para produzi-la", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form25 f25 = new Form25();
            f25.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Economizar energia ajuda a reduzir o gasto de eletricidade, diminuir a poluição e preservar os recursos naturais usados para produzi-la", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form25 f25 = new Form25();
            f25.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = Ecopoints.EcoPoints.ToString() + " EcoPoints";
            AtualizarPontos(-4, "Resposta errada! -4 ecopoints");
            MessageBox.Show("Economizar energia ajuda a reduzir o gasto de eletricidade, diminuir a poluição e preservar os recursos naturais usados para produzi-la", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form25 f25 = new Form25();
            f25.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            lblSaldo.Text = ecopoints.ToString() + " EcoPoints";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pequenas atitudes no dia a dia, como aproveitar a luz do sol e usar aparelhos só quando necessário, fazem muita diferença", "Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
