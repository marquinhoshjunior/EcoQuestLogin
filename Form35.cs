using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace EcoQuestLogin
{
    public partial class Form35 : Form
    {
        static string serverName = "localhost";                                          //localhost
        static string port = "5432";                                                            //porta default
        static string userName = "postgres";                                               //nome do administrador
        static string password = "minhasenha";                                             //senha do administrador
        static string databaseName = "Fecip";                                       //nome do banco de dados
        NpgsqlConnection pgsqlConnection = null;

        public Form35()
        {
            InitializeComponent();
        }

        private void CarregarBrindes()
        {
            string connString = String.Format("Server={0};Port={1};User Id={2};Password={3};Database={4};", serverName, port, userName, password, databaseName);
            DataTable dt = new DataTable();

            var conn = new NpgsqlConnection(connString);
            try
            {
                conn.Open();
                string query = "SELECT id, quantidade_de_brindes, produtos  FROM loja_de_pontos";

                using (var da = new NpgsqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                    dgvBrindes.DataSource = dt; // usa o mesmo dt declarado lá em cima
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar brindes: " + ex.Message);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarBrindes();
        }

        private void Form35_Load(object sender, EventArgs e)
        {
            CarregarBrindes();
        }
    }

}
