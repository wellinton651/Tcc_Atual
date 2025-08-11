namespace Tcc_01
{
    partial class FormOcorrencias
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbAluno = new ComboBox();
            cmbTipo = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            txtDescrição = new TextBox();
            btnSalvar = new Button();
            dgvOcorrencias = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnVoltarTelaProf = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOcorrencias).BeginInit();
            SuspendLayout();
            // 
            // cmbAluno
            // 
            cmbAluno.FormattingEnabled = true;
            cmbAluno.Location = new Point(134, 79);
            cmbAluno.Name = "cmbAluno";
            cmbAluno.Size = new Size(206, 23);
            cmbAluno.TabIndex = 0;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(199, 118);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(502, 158);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 2;
            // 
            // txtDescrição
            // 
            txtDescrição.Location = new Point(152, 153);
            txtDescrição.Name = "txtDescrição";
            txtDescrição.Size = new Size(260, 23);
            txtDescrição.TabIndex = 3;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(465, 113);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click_1;
            // 
            // dgvOcorrencias
            // 
            dgvOcorrencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOcorrencias.Location = new Point(89, 187);
            dgvOcorrencias.Name = "dgvOcorrencias";
            dgvOcorrencias.Size = new Size(618, 169);
            dgvOcorrencias.TabIndex = 5;
            dgvOcorrencias.CellContentClick += dgvOcorrencias_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(89, 82);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 6;
            label1.Text = "Aluno:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(89, 121);
            label2.Name = "label2";
            label2.Size = new Size(109, 15);
            label2.TabIndex = 7;
            label2.Text = "Tipo de ocorrência:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(90, 156);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 8;
            label3.Text = "Descrição:";
            // 
            // btnVoltarTelaProf
            // 
            btnVoltarTelaProf.Location = new Point(19, 12);
            btnVoltarTelaProf.Name = "btnVoltarTelaProf";
            btnVoltarTelaProf.Size = new Size(75, 23);
            btnVoltarTelaProf.TabIndex = 9;
            btnVoltarTelaProf.Text = "Voltar";
            btnVoltarTelaProf.UseVisualStyleBackColor = true;
            btnVoltarTelaProf.Click += btnVoltarTelaProf_Click;
            // 
            // FormOcorrencias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltarTelaProf);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvOcorrencias);
            Controls.Add(btnSalvar);
            Controls.Add(txtDescrição);
            Controls.Add(dateTimePicker1);
            Controls.Add(cmbTipo);
            Controls.Add(cmbAluno);
            Name = "FormOcorrencias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormOcorrencias";
            Load += FormOcorrencias_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOcorrencias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbAluno;
        private ComboBox cmbTipo;
        private DateTimePicker dateTimePicker1;
        private TextBox txtDescrição;
        private Button btnSalvar;
        private DataGridView dgvOcorrencias;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnVoltarTelaProf;
    }
}