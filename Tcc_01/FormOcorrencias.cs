using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class FormOcorrencias : Form
    {
        private int _idProfessor;

        public FormOcorrencias(int idProfessor)
        {
            InitializeComponent();
            _idProfessor = idProfessor;

            CarregarAlunos();
            CarregarTiposOcorrencia();
            CarregarOcorrencias();

            dgvOcorrencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOcorrencias.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvOcorrencias.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dgvOcorrencias.EnableHeadersVisualStyles = false;
            dgvOcorrencias.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvOcorrencias.DefaultCellStyle.BackColor = Color.White;
            dgvOcorrencias.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
        }


        private void FormOcorrencias_Load(object sender, EventArgs e)
        {

        }

        private void CarregarAlunos()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_aluno, nome FROM alunos ORDER BY nome", conn);
                    var reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbAluno.DataSource = dt;
                    cmbAluno.DisplayMember = "nome";
                    cmbAluno.ValueMember = "id_aluno";
                    cmbAluno.SelectedIndex = -1; // Nenhum selecionado inicialmente
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar alunos: " + ex.Message);
            }
        }

        private void CarregarTiposOcorrencia()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id_tipo, descricao FROM tipos_ocorrencia ORDER BY descricao", conn);
                    var reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbTipo.DataSource = dt;
                    cmbTipo.DisplayMember = "descricao";
                    cmbTipo.ValueMember = "id_tipo";
                    cmbTipo.SelectedIndex = -1; // Nenhum selecionado inicialmente
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar tipos de ocorrência: " + ex.Message);
            }
        }

        private void CarregarOcorrencias()
        {
            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open();

                    string query = @"
    SELECT a.nome AS Aluno,
           t.descricao AS Tipo,
           o.data_ocorrencias AS DataOcorrencia,
           o.descricao AS Descricao
    FROM ocorrencias o
    INNER JOIN alunos a ON o.id_aluno = a.id_aluno
    INNER JOIN tipos_ocorrencia t ON o.id_tipo = t.id_tipo
    WHERE o.id_professor = @idProfessor
      AND (@idAluno IS NULL OR o.id_aluno = @idAluno)
      AND (@idTipo IS NULL OR o.id_tipo = @idTipo)
    ORDER BY o.data_ocorrencias DESC";


                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idProfessor", _idProfessor);
                        cmd.Parameters.AddWithValue("@idAluno", cmbAluno.SelectedValue == null ? (object)DBNull.Value : cmbAluno.SelectedValue);
                        cmd.Parameters.AddWithValue("@idTipo", cmbTipo.SelectedValue == null ? (object)DBNull.Value : cmbTipo.SelectedValue);

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvOcorrencias.DataSource = dt;
                        dgvOcorrencias.ReadOnly = true;
                        dgvOcorrencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar ocorrências: " + ex.Message);
            }
        }

        // private void btnSalvar_Click(object sender, EventArgs e)


        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarOcorrencias();
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            if (cmbAluno.SelectedValue == null || cmbTipo.SelectedValue == null || string.IsNullOrWhiteSpace(txtDescrição.Text))
            {
                MessageBox.Show("Preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = ConexaoBD.ObterConexao())
                {
                    conn.Open(); // ← ESSA LINHA FALTAVA

                    var cmd = new MySqlCommand(
                        "INSERT INTO ocorrencias (id_aluno, data_ocorrencias, descricao, id_tipo, id_professor) " +
                        "VALUES (@id_aluno, @data_ocorrencias, @descricao, @id_tipo, @id_professor)",
                        conn
                    );

                    cmd.Parameters.AddWithValue("@id_aluno", cmbAluno.SelectedValue);
                    cmd.Parameters.AddWithValue("@data_ocorrencias", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@descricao", txtDescrição.Text.Trim());
                    cmd.Parameters.AddWithValue("@id_tipo", cmbTipo.SelectedValue);
                    cmd.Parameters.AddWithValue("@id_professor", _idProfessor);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ocorrência cadastrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDescrição.Clear();
                CarregarOcorrencias(); // Atualiza lista
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar ocorrência: " + ex.Message);
            }
        }

        private void dgvOcorrencias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvOcorrencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;  // Colunas preenchem toda largura
            dgvOcorrencias.RowHeadersVisible = false;                                  // Esconde cabeçalho da linha (lado esquerdo)
            dgvOcorrencias.AllowUserToResizeColumns = false;                          // Bloqueia redimensionar colunas
            dgvOcorrencias.AllowUserToResizeRows = false;                             // Bloqueia redimensionar linhas
            dgvOcorrencias.AllowUserToAddRows = false;                                // Remove linha em branco para adicionar
            dgvOcorrencias.AllowUserToDeleteRows = false;                             // Evita excluir linhas via grid
            dgvOcorrencias.MultiSelect = false;                                       // Seleciona só 1 linha por vez (opcional)
            dgvOcorrencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;   // Seleciona a linha inteira
        }

        private void btnVoltarTelaProf_Click(object sender, EventArgs e)
        {
           
        }
    }
}
