using EcoQuestAdmin;
using Microsoft.VisualBasic.ApplicationServices;
using Npgsql;
using System;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;



namespace EcoQuestLogin
{
    public partial class Form1 : Form
    {
        static string serverName = "localhost";
        static string port = "5432";
        static string userName = "postgres";
        static string password = "minhasenha";
        static string databaseName = "Fecip";
        NpgsqlConnection pgsqlConnection = null;
        string connString = null;

        public Form1()
        {
            InitializeComponent();
        }


        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }




        private void pictureBox1_Click(object sender, EventArgs e)
        {


        }

        private void backgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 novaJanela = new Form3(); // cria o segundo form
            novaJanela.ShowDialog(); // abre como janela normal (bloqueia a primeira)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = login_txtb.Text;
            string senha = senha1_txtb.Text;
            bool encontrado = false;

            connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);

            // Corrigido: criar e abrir a conexão antes de usar em cmdLog
            using (var pgsqlConnectionLog = new NpgsqlConnection(connString))
            {
                pgsqlConnectionLog.Open();
                string sqlLog = "INSERT INTO log_acesso(usuario_nome) VALUES(@usuario)";
                using (var cmdLog = new NpgsqlCommand(sqlLog, pgsqlConnectionLog))
                {
                    cmdLog.Parameters.AddWithValue("usuario", login_txtb.Text);
                    cmdLog.ExecuteNonQuery();
                }
                pgsqlConnectionLog.Close();
            }

            try
            {
                using (pgsqlConnection = new NpgsqlConnection(connString))
                {
                    pgsqlConnection.Open();
                    string sql = "SELECT COUNT(*) FROM usuario WHERE nome = @nome AND senha = @senha;";
                    using (var cmd = new NpgsqlCommand(sql, pgsqlConnection))
                    {
                        cmd.Parameters.AddWithValue("nome", login);
                        cmd.Parameters.AddWithValue("senha", senha);



                        long count = (long)cmd.ExecuteScalar();
                        encontrado = count > 0;
                    }
                    pgsqlConnection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar banco: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (encontrado)
            {
                BancoUsuarios.UsuarioLogado = login;

                
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string updatePontos = "UPDATE usuario SET pontos = pontos + 1 WHERE nome = @nome";
                    using (var cmdUpdate = new NpgsqlCommand(updatePontos, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("nome", login);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }

                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();

            }
            else

                MessageBox.Show("Usuário ou senha incorretos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            if (login == "admin" && senha == "admin123")
            {
                BancoUsuarios.UsuarioLogado = "admin";
                FormAdmin formAdmin = new FormAdmin();
                formAdmin.Show();
                this.Hide();
            }

            if (login == "AgntSaude" && senha == "Saude123")
            {
                BancoUsuarios.UsuarioLogado = "AgntSaude";
                FormSaude formSaude = new FormSaude();
                formSaude.Show();
                this.Hide();
            }
        }

        private void senha1_txtb_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            if (senha1_txtb.Text == "Senha:")
            {
                senha1_txtb.Text = "";
                senha1_txtb.UseSystemPasswordChar = true; // ativa os asteriscos
            }
        }

        private void login_txtb_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void login_txtb_Click(object sender, EventArgs e)
        {
            login_txtb.Text = "";

        }

        private void senha1_txtb_Click(object sender, EventArgs e)
        {
            senha1_txtb.Text = "";
            senha1_txtb.UseSystemPasswordChar = true; //nao aparecer a senha e ficar só bolinha rs
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        
    }
}

