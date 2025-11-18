using Microsoft.VisualBasic;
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
    public partial class Form7 : Form
    {
        static string serverName = "localhost";                                          //localhost
        static string port = "5432";                                                            //porta default
        static string userName = "postgres";                                               //nome do administrador
        static string password = "minhasenha";                                             //senha do administrador
        static string databaseName = "Fecip";                                       //nome do banco de dados
        NpgsqlConnection pgsqlConnection = null;
        static string connString = null;
        int pontos_para_resgate = 0;
        public Form7()
        {
            InitializeComponent();
            this.Load += new EventHandler(FormLoja_Load);
        }

        private void FormLoja_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bem-vindo(a) à Loja de EcoPoints! Aqui você pode trocar seus EcoPoints por brindes ecológicos. Confira nossos produtos e faça seu resgate! Atenção só uma unidade por pessoa", "Loja de Pontos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = BancoUsuarios.UltimoUsuario;
            const int custo = 50; // pontos necessários
            int idProduto = 1;    // id do brinde no banco (exemplo)


            string connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);

            DataTable dt = new DataTable();
    // Abre a conexão
                var conn = new NpgsqlConnection(connString);
            
                conn.Open();

                // Primeiro verifica se o brinde ainda tem quantidade
                string sqlCheck = "SELECT quantidade_de_brindes FROM loja_de_pontos WHERE id = @idProduto";
            var cmdCheck = new NpgsqlCommand(sqlCheck, conn);
                
                    cmdCheck.Parameters.AddWithValue("@idProduto", idProduto);

                    object qtdResult = cmdCheck.ExecuteScalar();

                    if (qtdResult != null && Convert.ToInt32(qtdResult) > 0)
                    {
                        // IF: usuário tem pontos e brinde disponível
                        string sql = @"UPDATE usuario SET pontos = pontos - @custo 
                           WHERE nome = @nome AND pontos >= @custo 
                           RETURNING pontos;";

                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@custo", custo);
                            cmd.Parameters.AddWithValue("@nome", usuario);

                            var result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                // Atualiza quantidade do brinde
                                string sqlUpdateBrinde = "UPDATE loja_de_pontos SET quantidade_de_brindes = quantidade_de_brindes - 1 WHERE id = @idProduto";
                                using (var cmdBrinde = new NpgsqlCommand(sqlUpdateBrinde, conn))
                                {
                                    cmdBrinde.Parameters.AddWithValue("@idProduto", idProduto);
                                    cmdBrinde.ExecuteNonQuery();
                                }

                                int pontosRestantes = Convert.ToInt32(result);
                                lblSaldo.Text = usuario + " → " + pontosRestantes + " pontos";

                                MessageBox.Show("Resgate efetuado com sucesso!", "Sucesso",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                // ELSE: não tem pontos suficientes
                                MessageBox.Show("Você não tem pontos suficientes para resgatar este brinde.",
                                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    else
                    {
                        // ELSE: brinde esgotado
                        MessageBox.Show("Este brinde está esgotado.",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            
        



        private void label1_Click(object sender, EventArgs e)
        {
            string connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};",
                serverName, port, userName, password, databaseName);

            DataTable dt = new DataTable();

            using (NpgsqlConnection pgsqlConnection = new NpgsqlConnection(connString))
            {
                // Abre a conexão
                pgsqlConnection.Open();

                string cmdSeleciona = "Select * from usuario Where nome like @nome";

                using (NpgsqlCommand cmd = new NpgsqlCommand(cmdSeleciona, pgsqlConnection))
                {
                    cmd.Parameters.AddWithValue("@nome", "%" + BancoUsuarios.UltimoUsuario + "%");

                    using (NpgsqlDataAdapter Adpt = new NpgsqlDataAdapter(cmd))
                    {
                        Adpt.Fill(dt);
                    }
                }

                pgsqlConnection.Close();
            }


            var sb = new System.Text.StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine("Nome: " + row["nome"].ToString() + " - " + row["pontos"].ToString());
                decimal pontos_para_resgate = Convert.ToDecimal(row["pontos"]);

            }


            lblSaldo.Text = sb.Length > 0 ? sb.ToString().TrimEnd() : "Nenhum usuário encontrado.";
        }



        private void button2_Click(object sender, EventArgs e)
        {
            string usuario = BancoUsuarios.UltimoUsuario;
            const int custo = 75;
            int idProduto = 2;

            string connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);

            DataTable dt = new DataTable();
         
         

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

               
                string sqlCheck = "SELECT quantidade_de_brindes FROM loja_de_pontos WHERE id = @idProduto";
                using (var cmdCheck = new NpgsqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@idProduto", idProduto);

                    object qtdResult = cmdCheck.ExecuteScalar();

                    if (qtdResult != null && Convert.ToInt32(qtdResult) > 0)
                    {
                        string sql = @"UPDATE usuario SET pontos = pontos - @custo 
                           WHERE nome = @nome AND pontos >= @custo 
                           RETURNING pontos;";

                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@custo", custo);
                            cmd.Parameters.AddWithValue("@nome", usuario);

                            var result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                // Atualiza quantidade do brinde
                                string sqlUpdateBrinde = "UPDATE loja_de_pontos SET quantidade_de_brindes = quantidade_de_brindes - 1 WHERE id = @idProduto";
                                using (var cmdBrinde = new NpgsqlCommand(sqlUpdateBrinde, conn))
                                {
                                    cmdBrinde.Parameters.AddWithValue("@idProduto", idProduto);
                                    cmdBrinde.ExecuteNonQuery();
                                }

                                int pontosRestantes = Convert.ToInt32(result);
                                lblSaldo.Text = usuario + " → " + pontosRestantes + " pontos";

                                MessageBox.Show("Resgate efetuado com sucesso!", "Sucesso",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                               
                                MessageBox.Show("Você não tem pontos suficientes para resgatar este brinde.",
                                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    else
                    {
                        
                        MessageBox.Show("Este brinde está esgotado.",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string usuario = BancoUsuarios.UltimoUsuario;
            const int custo = 85; 
            int idProduto = 3;

            string connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);

            DataTable dt = new DataTable();

            using (var conn = new NpgsqlConnection(connString))
            {

                conn.Open();

              
                string sqlCheck = "SELECT quantidade_de_brindes FROM loja_de_pontos WHERE id = @idProduto";
                using (var cmdCheck = new NpgsqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@idProduto", idProduto);

                    object qtdResult = cmdCheck.ExecuteScalar();

                    if (qtdResult != null && Convert.ToInt32(qtdResult) > 0)
                    {
                       
                        string sql = @"UPDATE usuario SET pontos = pontos - @custo 
                           WHERE nome = @nome AND pontos >= @custo 
                           RETURNING pontos;";

                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@custo", custo);
                            cmd.Parameters.AddWithValue("@nome", usuario);

                            var result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                
                                string sqlUpdateBrinde = "UPDATE loja_de_pontos SET quantidade_de_brindes = quantidade_de_brindes - 1 WHERE id = @idProduto";
                                using (var cmdBrinde = new NpgsqlCommand(sqlUpdateBrinde, conn))
                                {
                                    cmdBrinde.Parameters.AddWithValue("@idProduto", idProduto);
                                    cmdBrinde.ExecuteNonQuery();
                                }

                                int pontosRestantes = Convert.ToInt32(result);
                                lblSaldo.Text = usuario + " → " + pontosRestantes + " pontos";

                                MessageBox.Show("Resgate efetuado com sucesso!", "Sucesso",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Você não tem pontos suficientes para resgatar este brinde.",
                                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    else
                    {
                        
                        MessageBox.Show("Este brinde está esgotado.",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string usuario = BancoUsuarios.UltimoUsuario;
            const int custo = 95; 
            int idProduto = 4;

            string connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);

            DataTable dt = new DataTable();
            using (var conn = new NpgsqlConnection(connString))
            {
         
                conn.Open();

                
                string sqlCheck = "SELECT quantidade_de_brindes FROM loja_de_pontos WHERE id = @idProduto";
                using (var cmdCheck = new NpgsqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@idProduto", idProduto);

                    object qtdResult = cmdCheck.ExecuteScalar();

                    if (qtdResult != null && Convert.ToInt32(qtdResult) > 0)
                    {
                        
                        string sql = @"UPDATE usuario SET pontos = pontos - @custo 
                           WHERE nome = @nome AND pontos >= @custo 
                           RETURNING pontos;";

                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@custo", custo);
                            cmd.Parameters.AddWithValue("@nome", usuario);

                            var result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                
                                string sqlUpdateBrinde = "UPDATE loja_de_pontos SET quantidade_de_brindes = quantidade_de_brindes - 1 WHERE id = @idProduto";
                                using (var cmdBrinde = new NpgsqlCommand(sqlUpdateBrinde, conn))
                                {
                                    cmdBrinde.Parameters.AddWithValue("@idProduto", idProduto);
                                    cmdBrinde.ExecuteNonQuery();
                                }

                                int pontosRestantes = Convert.ToInt32(result);
                                lblSaldo.Text = usuario + " → " + pontosRestantes + " pontos";

                                MessageBox.Show("Resgate efetuado com sucesso!", "Sucesso",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                
                                MessageBox.Show("Você não tem pontos suficientes para resgatar este brinde.",
                                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    else
                    {
                       
                        MessageBox.Show("Este brinde está esgotado.",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

            }
        }
    }
}
