using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class FormOcorrênciaAluno : Form
    {
        private int idAluno; // Recebe o id do aluno logado

        public FormOcorrênciaAluno(int idAluno)
        {
            InitializeComponent();
            this.idAluno = idAluno;
            CarregarOcorrenciasAluno();
        }

        private void CarregarOcorrenciasAluno()
        {
            string connStr = "server=localhost;user=root;database=sistema_escolar;password=daitogito651;";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string sql = @"
                        SELECT p.nome AS 'Professor', 
                               t.descricao AS 'Tipo de Ocorrência', 
                               o.data_ocorrencia AS 'data_ocorrencias'
                        FROM ocorrencias o
                        JOIN professores p ON o.id_professor = p.id_professor
                        JOIN tipos_ocorrencia t ON o.id_tipo_ocorrencia = t.id_tipo_ocorrencia
                        WHERE o.id_aluno = @idAluno
                        ORDER BY o.data_ocorrencias DESC;
                    ";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@idAluno", idAluno);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvOcorrenciasAluno.DataSource = dt;
                    dgvOcorrenciasAluno.AutoResizeColumns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar ocorrências: " + ex.Message);
                }
            }
        }
        }
    }