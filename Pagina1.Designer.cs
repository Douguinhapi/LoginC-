namespace Estudo_Instramed42
{
    partial class Pagina1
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
            LbPagina1Titulo = new Label();
            GpPagina1 = new GroupBox();
            Bt3Pagina1 = new Button();
            Bt2Pagina1 = new Button();
            Bt1Pagina1 = new Button();
            GpPagina1.SuspendLayout();
            SuspendLayout();
            // 
            // LbPagina1Titulo
            // 
            LbPagina1Titulo.AutoSize = true;
            LbPagina1Titulo.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LbPagina1Titulo.Location = new Point(66, 37);
            LbPagina1Titulo.Name = "LbPagina1Titulo";
            LbPagina1Titulo.Size = new Size(301, 24);
            LbPagina1Titulo.TabIndex = 0;
            LbPagina1Titulo.Text = "Escolha Uma das operações";
            // 
            // GpPagina1
            // 
            GpPagina1.BackColor = SystemColors.InactiveCaption;
            GpPagina1.Controls.Add(Bt3Pagina1);
            GpPagina1.Controls.Add(Bt2Pagina1);
            GpPagina1.Controls.Add(Bt1Pagina1);
            GpPagina1.Location = new Point(114, 93);
            GpPagina1.Name = "GpPagina1";
            GpPagina1.Size = new Size(204, 197);
            GpPagina1.TabIndex = 1;
            GpPagina1.TabStop = false;
            GpPagina1.Text = "Opções";
            // 
            // Bt3Pagina1
            // 
            Bt3Pagina1.BackColor = SystemColors.ActiveCaption;
            Bt3Pagina1.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bt3Pagina1.Location = new Point(44, 145);
            Bt3Pagina1.Name = "Bt3Pagina1";
            Bt3Pagina1.Size = new Size(113, 35);
            Bt3Pagina1.TabIndex = 2;
            Bt3Pagina1.Text = "Calcula Imc";
            Bt3Pagina1.UseVisualStyleBackColor = false;
            Bt3Pagina1.Click += Bt3Pagina1_Click;
            // 
            // Bt2Pagina1
            // 
            Bt2Pagina1.BackColor = SystemColors.ActiveCaption;
            Bt2Pagina1.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bt2Pagina1.Location = new Point(44, 91);
            Bt2Pagina1.Name = "Bt2Pagina1";
            Bt2Pagina1.Size = new Size(113, 35);
            Bt2Pagina1.TabIndex = 2;
            Bt2Pagina1.Text = "Regra de 3";
            Bt2Pagina1.UseVisualStyleBackColor = false;
            Bt2Pagina1.Click += Bt2Pagina1_Click;
            // 
            // Bt1Pagina1
            // 
            Bt1Pagina1.BackColor = SystemColors.ActiveCaption;
            Bt1Pagina1.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bt1Pagina1.Location = new Point(44, 36);
            Bt1Pagina1.Name = "Bt1Pagina1";
            Bt1Pagina1.Size = new Size(113, 35);
            Bt1Pagina1.TabIndex = 2;
            Bt1Pagina1.Text = "Média";
            Bt1Pagina1.UseVisualStyleBackColor = false;
            Bt1Pagina1.Click += Bt1Pagina1_Click;
            // 
            // Pagina1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(432, 331);
            Controls.Add(GpPagina1);
            Controls.Add(LbPagina1Titulo);
            Name = "Pagina1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pagina1";
            GpPagina1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LbPagina1Titulo;
        private GroupBox GpPagina1;
        private Button Bt3Pagina1;
        private Button Bt2Pagina1;
        private Button Bt1Pagina1;
    }
}