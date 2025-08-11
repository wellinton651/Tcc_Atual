namespace Tcc_01
{
    partial class FormOcorrênciaAluno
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
            dgvOcorrenciasAluno = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvOcorrenciasAluno).BeginInit();
            SuspendLayout();
            // 
            // dgvOcorrenciasAluno
            // 
            dgvOcorrenciasAluno.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOcorrenciasAluno.Location = new Point(62, 197);
            dgvOcorrenciasAluno.Name = "dgvOcorrenciasAluno";
            dgvOcorrenciasAluno.Size = new Size(707, 194);
            dgvOcorrenciasAluno.TabIndex = 0;
            // 
            // FormOcorrênciaAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvOcorrenciasAluno);
            Name = "FormOcorrênciaAluno";
            Text = "FormOcorrênciaAluno";
            ((System.ComponentModel.ISupportInitialize)dgvOcorrenciasAluno).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvOcorrenciasAluno;
    }
}