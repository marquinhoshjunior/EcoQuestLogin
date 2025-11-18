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
    public partial class FormSaude : Form
    {
        string conexao = "Host=localhost;Username=postgres;Password=minhasenha;Database=Fecip;";

        public FormSaude()
        {
            InitializeComponent();
        }
        

        private void AtualizarRelatorio()
        {
            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();
                string sql = "SELECT nome_video, visualizacoes FROM vd_saude ORDER BY visualizacoes DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt; // se usar DataGridView
                }
            }
        }
        private void FormSaude_Load(object sender, EventArgs e)
        {
            AtualizarRelatorio();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
