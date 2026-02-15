namespace SistemaMvc_EleccionesReina
{
    partial class FrmResultados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmResultados));
            label1 = new Label();
            dgvResultados = new DataGridView();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(560, 77);
            label1.Name = "label1";
            label1.Size = new Size(482, 50);
            label1.TabIndex = 1;
            label1.Text = "RACKING DE RESULTADOS";
            // 
            // dgvResultados
            // 
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(510, 195);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.RowHeadersWidth = 72;
            dgvResultados.Size = new Size(578, 697);
            dgvResultados.TabIndex = 2;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.White;
            btnVolver.Image = (Image)resources.GetObject("btnVolver.Image");
            btnVolver.Location = new Point(86, 85);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(49, 46);
            btnVolver.TabIndex = 22;
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmResultados
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1572, 975);
            Controls.Add(btnVolver);
            Controls.Add(dgvResultados);
            Controls.Add(label1);
            Name = "FrmResultados";
            Text = "FrmResultados";
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvResultados;
        private Button btnVolver;
    }
}