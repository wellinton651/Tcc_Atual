using System;
using System.Drawing;
using System.Windows.Forms;
using Tcc_01.Properties; // se usar recursos do projeto

namespace Tcc_01
{
    public partial class TelaProfessor : Form
    {
        private int idProfessor;
        private string nomeProfessor;
        public UsuarioLogado usuario;

        // --- Construtor principal (use este ao abrir a tela a partir do login) ---
        public TelaProfessor(UsuarioLogado usuarioLogado)
        {
            InitializeComponent();

            // garante que não fique nulo
            this.usuario = usuarioLogado ?? new UsuarioLogado { Id = 0, Nome = "Professor", Tipo = "Professor" };
            this.idProfessor = this.usuario.Id;
            this.nomeProfessor = this.usuario.Nome ?? string.Empty;

            // aplicar tema / inicializações
            try { Tema.Aplicar(this); } catch { /* se não usar Tema, ignore */ }

            this.Text = $"Tela do Professor - {this.nomeProfessor}";
        }

        // --- Sobrecarga compatível: TelaProfessor(int id, string nome) ---
        public TelaProfessor(int id, string nome)
            : this(new UsuarioLogado { Id = id, Nome = nome, Tipo = "Professor" })
        {
        }

        // --- Sobrecarga compatível: TelaProfessor(int id, string nome, UsuarioLogado usuarioLogado) ---
        public TelaProfessor(int id, string nome, UsuarioLogado usuarioLogado)
            : this(usuarioLogado ?? new UsuarioLogado { Id = id, Nome = nome, Tipo = "Professor" })
        {
        }

        // ------------------ Métodos do form (ex.: menús, ajustes de fonte) ------------------

        private void temaEscuroToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Tema.ModoEscuro = !Tema.ModoEscuro;
            Tema.Aplicar(this);

            try
            {
                if (temaEscuroToolStripMenuItem.Text == "Tema Escuro")
                    temaEscuroToolStripMenuItem.Text = "Tema Claro";
                else
                    temaEscuroToolStripMenuItem.Text = "Tema Escuro";
            }
            catch { }
        }

        private void AlterarTamanhoFonte(float tamanho)
        {
            foreach (Control controle in this.Controls)
                controle.Font = new Font(controle.Font.FontFamily, tamanho, controle.Font.Style);

            MessageBox.Show($"Tamanho da fonte alterado para {tamanho}pt!", "Configuração", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void fontePequenaToolStripMenuItem_Click(object sender, EventArgs e) => AlterarTamanhoFonte(8.0f);
        private void fonteMédiaToolStripMenuItem_Click(object sender, EventArgs e) => AlterarTamanhoFonte(10.0f);
        private void fonteGrandeToolStripMenuItem_Click(object sender, EventArgs e) => AlterarTamanhoFonte(12.0f);

        private void ocorrênciasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // passa o usuário para a tela de ocorrências (opcional, útil para filtros)
            var formOcorrencias = new FormOcorrencias(idProfessor);
            formOcorrencias.Show();
            this.Hide();
        }

        private void btnVoltarLogin_Click(object sender, EventArgs e)
        {
            var loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

        // aqui você pode adicionar métodos que usem this.usuario ou this.idProfessor para filtrar dados
    }
}
