using AxWMPLib;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EcoQuestLogin
{
    public partial class Form6 : Form
    {
        string conexao = "Host=localhost;Username=postgres;Password=minhasenha;Database=Fecip;";
        public Form6()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nomeVideo = "Video 1";
            string caminhoVideo = "C:/Users/heriq/Videos/ecoquest/video 1.mp4";
            axWindowsMediaPlayer1.URL = caminhoVideo;
            axWindowsMediaPlayer1.Ctlcontrols.pause();
            axWindowsMediaPlayer1.Ctlcontrols.play();
            RegistrarVisualizacao(nomeVideo);

            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();

                // Verifica se o vídeo já existe na tabela
                string sqlSelect = "SELECT visualizacoes FROM vd_saude WHERE nome_video = @nome";
                using (var cmdSelect = new NpgsqlCommand(sqlSelect, conn))
                {
                    cmdSelect.Parameters.AddWithValue("@nome", nomeVideo);
                    var result = cmdSelect.ExecuteScalar();

                    if (result != null)
                    {
                        // Atualiza +1 visualização
                        string sqlUpdate = "UPDATE vd_saude SET visualizacoes = visualizacoes + 1 WHERE nome_video = @nome";
                        using (var cmdUpdate = new NpgsqlCommand(sqlUpdate, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdUpdate.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Cria o registro com 1 visualização
                        string sqlInsert = "INSERT INTO vd_saude (nome_video, visualizacoes) VALUES (@nome, 1)";
                        using (var cmdInsert = new NpgsqlCommand(sqlInsert, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdInsert.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void RegistrarVisualizacao(string nomeVideo)
        {

        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nomeVideo = "Video 2";
            string caminhoVideo = "C:/Users/heriq/Videos/ecoquest/video 2.mp4";
            axWindowsMediaPlayer1.URL = caminhoVideo;
            axWindowsMediaPlayer1.Ctlcontrols.pause();
            axWindowsMediaPlayer1.Ctlcontrols.play();
            RegistrarVisualizacao(nomeVideo);

            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();

                // Verifica se o vídeo já existe na tabela
                string sqlSelect = "SELECT visualizacoes FROM vd_saude WHERE nome_video = @nome";
                using (var cmdSelect = new NpgsqlCommand(sqlSelect, conn))
                {
                    cmdSelect.Parameters.AddWithValue("@nome", nomeVideo);
                    var result = cmdSelect.ExecuteScalar();

                    if (result != null)
                    {
                        // Atualiza +1 visualização
                        string sqlUpdate = "UPDATE vd_saude SET visualizacoes = visualizacoes + 1 WHERE nome_video = @nome";
                        using (var cmdUpdate = new NpgsqlCommand(sqlUpdate, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdUpdate.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Cria o registro com 1 visualização
                        string sqlInsert = "INSERT INTO vd_saude (nome_video, visualizacoes) VALUES (@nome, 1)";
                        using (var cmdInsert = new NpgsqlCommand(sqlInsert, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdInsert.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            string nomeVideo = "Video 3";
            string caminhoVideo = "C:/Users/heriq/Videos/ecoquest/video 3.mp4";
            axWindowsMediaPlayer1.URL = caminhoVideo;
            axWindowsMediaPlayer1.Ctlcontrols.pause();
            axWindowsMediaPlayer1.Ctlcontrols.play();
            RegistrarVisualizacao(nomeVideo);

            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();

                // Verifica se o vídeo já existe na tabela
                string sqlSelect = "SELECT visualizacoes FROM vd_saude WHERE nome_video = @nome";
                using (var cmdSelect = new NpgsqlCommand(sqlSelect, conn))
                {
                    cmdSelect.Parameters.AddWithValue("@nome", nomeVideo);
                    var result = cmdSelect.ExecuteScalar();

                    if (result != null)
                    {
                        // Atualiza +1 visualização
                        string sqlUpdate = "UPDATE vd_saude SET visualizacoes = visualizacoes + 1 WHERE nome_video = @nome";
                        using (var cmdUpdate = new NpgsqlCommand(sqlUpdate, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdUpdate.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Cria o registro com 1 visualização
                        string sqlInsert = "INSERT INTO vd_saude (nome_video, visualizacoes) VALUES (@nome, 1)";
                        using (var cmdInsert = new NpgsqlCommand(sqlInsert, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdInsert.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            string nomeVideo = "Video 4";
            string caminhoVideo = "C:/Users/heriq/Videos/ecoquest/video 4.mp4";
            axWindowsMediaPlayer1.URL = caminhoVideo;
            axWindowsMediaPlayer1.Ctlcontrols.pause();
            axWindowsMediaPlayer1.Ctlcontrols.play();
            RegistrarVisualizacao(nomeVideo);

            using (var conn = new NpgsqlConnection(conexao))
            {
                conn.Open();

                // Verifica se o vídeo já existe na tabela
                string sqlSelect = "SELECT visualizacoes FROM vd_saude WHERE nome_video = @nome";
                using (var cmdSelect = new NpgsqlCommand(sqlSelect, conn))
                {
                    cmdSelect.Parameters.AddWithValue("@nome", nomeVideo);
                    var result = cmdSelect.ExecuteScalar();

                    if (result != null)
                    {
                        // Atualiza +1 visualização
                        string sqlUpdate = "UPDATE vd_saude SET visualizacoes = visualizacoes + 1 WHERE nome_video = @nome";
                        using (var cmdUpdate = new NpgsqlCommand(sqlUpdate, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdUpdate.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Cria o registro com 1 visualização
                        string sqlInsert = "INSERT INTO vd_saude (nome_video, visualizacoes) VALUES (@nome, 1)";
                        using (var cmdInsert = new NpgsqlCommand(sqlInsert, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@nome", nomeVideo);
                            cmdInsert.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}
