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
    public partial class Form34 : Form
    {
        static string serverName = "localhost";
        static string port = "5432";
        static string userName = "postgres";
        static string password = "minhasenha";
        static string databaseName = "Fecip";
        NpgsqlConnection pgsqlConnection = null;
        string connString = null;
        public Form34()
        {
            InitializeComponent();
        }

        private void Form34_Load(object sender, EventArgs e)
        {
            string conexao = "Host=localhost;Port=5432;Username=postgres;Password=minhasenha;Database=Fecip";

            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();
                string sql = "SELECT nome FROM usuario";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    listBoxUsuarios.Items.Clear();
                    while (reader.Read())
                    {
                        listBoxUsuarios.Items.Add(reader.GetString(0));
                    }
                }
            }
        }




        private void listBoxUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (listBoxUsuarios.SelectedItem != null && !string.IsNullOrWhiteSpace(txtPontos.Text))
            {
                string usuario = listBoxUsuarios.SelectedItem.ToString();
                if (!int.TryParse(txtPontos.Text, out int novosPontos))
                {
                    MessageBox.Show("Informe um número válido em Pontos.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string conexao = "Host=localhost;Port=5432;Username=postgres;Password=minhasenha;Database=Fecip";

                using (var conn = new NpgsqlConnection(conexao))
                {
                    conn.Open();
                    string sql = "UPDATE usuario SET pontos = @pontos WHERE nome = @nome";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("pontos", novosPontos);
                        cmd.Parameters.AddWithValue("nome", usuario);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Pontos atualizados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Selecione um usuário e informe os pontos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBoxUsuarios.SelectedItem != null && !string.IsNullOrWhiteSpace(txtPontos.Text))
            {
                string usuario = listBoxUsuarios.SelectedItem.ToString();
                if (!int.TryParse(txtPontos.Text, out int novosPontos))
                {
                    MessageBox.Show("Informe um número válido em Pontos.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string conexao = "Host=localhost;Port=5432;Username=postgres;Password=minhasenha;Database=Fecip";

                using (var conn = new NpgsqlConnection(conexao))
                {
                    conn.Open();
                    string sql = "UPDATE usuario SET pontos = pontos + @pontos WHERE nome = @nome";


                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("pontos", novosPontos);
                        cmd.Parameters.AddWithValue("nome", usuario);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Pontos atualizados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Selecione um usuário e informe os pontos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBoxUsuarios.SelectedItem != null && txtSenhaNova.Text != "")
            {
                string usuario = listBoxUsuarios.SelectedItem.ToString();
                string novaSenha = txtSenhaNova.Text;

                string conexao = "Host=localhost;Port=5432;Username=postgres;Password=minhasenha;Database=Fecip";

                using (var conn = new NpgsqlConnection(conexao))
                {
                    conn.Open();
                    string sql = "UPDATE usuario SET senha = @senha WHERE nome = @nome";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("senha", novaSenha);
                        cmd.Parameters.AddWithValue("nome", usuario);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Senha alterada com sucesso!");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string conexao = "Host=localhost;Port=5432;Username=postgres;Password=minhasenha;Database=Fecip";

            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();
                string sql = "SELECT usuario_nome, data_hora FROM log_acesso ORDER BY data_hora DESC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    listBoxLogins.Items.Clear();
                    while (reader.Read())
                    {
                        listBoxLogins.Items.Add($"{reader.GetString(0)} - {reader.GetDateTime(1)}");
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);
            DataTable dt = new DataTable();


            using (pgsqlConnection = new NpgsqlConnection(connString))
            {
                // abre a conexão com o PgSQL e define a instrução SQL
                pgsqlConnection.Open();
                string cmdinserir = "delete from usuario where nome= '" + listBoxUsuarios.Text + "'";

                using (NpgsqlDataAdapter Adpt = new NpgsqlDataAdapter(cmdinserir, pgsqlConnection))
                {
                    Adpt.Fill(dt);
                }


                pgsqlConnection.Close();
                listBoxUsuarios.Items.Remove(listBoxUsuarios.SelectedItem);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string conexao = "Host=localhost;Port=5432;Username=postgres;Password=minhasenha;Database=Fecip";

            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();
                string sql = "SELECT usuario_nome, data_hora FROM log_acesso ORDER BY data_hora DESC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    listBoxLogins.Items.Clear();
                    while (reader.Read())
                    {
                        listBoxLogins.Items.Add($"{reader.GetString(0)} - {reader.GetDateTime(1)}");
                    }
                }
            }
        }
    }
}
