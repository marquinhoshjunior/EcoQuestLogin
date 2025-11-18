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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EcoQuestLogin
{
    public partial class Form3 : Form
    {
         string serverName = "localhost";                                          //localhost
        static string port = "5432";                                                            //porta default
        static string userName = "postgres";                                               //nome do administrador
        static string password = "minhasenha";                                             //senha do administrador
        static string databaseName = "Fecip";                                       //nome do banco de dados
        NpgsqlConnection pgsqlConnection = null;
        static string connString = null;
        int pontos_para_resgate = 0;


        private int qtdSenhas = 0;


        public Form3()
        {
            InitializeComponent();
        }

        private void criar_bt_Click(object sender, EventArgs e)
        { 
            string nome = usuario_txtb.Text;
            string senha = senha_txtb.Text;
            string confirmar = confirmarSenha_txtb.Text;

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Preencha todos os campos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (senha != confirmar)
            {
                MessageBox.Show("Senha inválida", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string connString = String.Format(
                    "Server={0};Port={1};User Id={2};Password={3};Database={4};",
                    serverName, port, userName, password, databaseName);

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string check = "SELECT COUNT(*) FROM usuario WHERE nome = @nome";
                    using (var cmdCheck = new NpgsqlCommand(check, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@nome", nome);
                        int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (existe > 0)
                        {
                            MessageBox.Show("Usuário já existe! Escolha outro nome.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    string cmdinserir = "INSERT INTO usuario (nome, senha, pontos) VALUES (@nome, @senha,0)";

                    using (var cmd = new NpgsqlCommand(cmdinserir, conn))
                    {
                        cmd.Parameters.AddWithValue("nome", nome);
                        cmd.Parameters.AddWithValue("senha", senha);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Usuário criado com sucesso! " + nome, "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar usuário: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }







        private void senha_txtb_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void confirmarSenha_txtb_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void usuario_txtb_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
