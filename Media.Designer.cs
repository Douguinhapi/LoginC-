namespace Estudo_Instramed42
{
    partial class Media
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
            BtVoltar2 = new Button();
            label1 = new Label();
            TxtMedia1 = new TextBox();
            TxtMedia2 = new TextBox();
            TxtMedia3 = new TextBox();
            GpMedia = new GroupBox();
            BtLimpar = new Button();
            LbResultadoMedia = new Label();
            BtCalcularMedia = new Button();
            BtFechar = new Button();
            GpMedia.SuspendLayout();
            SuspendLayout();
            // 
            // BtVoltar2
            // 
            BtVoltar2.BackColor = SystemColors.ActiveCaption;
            BtVoltar2.Font = new Font("Stencil", 9F);
            BtVoltar2.Location = new Point(12, 400);
            BtVoltar2.Name = "BtVoltar2";
            BtVoltar2.Size = new Size(84, 38);
            BtVoltar2.TabIndex = 1;
            BtVoltar2.Text = "Voltar";
            BtVoltar2.UseVisualStyleBackColor = false;
            BtVoltar2.Click += BtVoltar2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(179, 40);
            label1.Name = "label1";
            label1.Size = new Size(328, 24);
            label1.TabIndex = 2;
            label1.Text = "Digite 3 numéros para a média";
            // 
            // TxtMedia1
            // 
            TxtMedia1.Location = new Point(25, 26);
            TxtMedia1.Name = "TxtMedia1";
            TxtMedia1.PlaceholderText = "Número 1";
            TxtMedia1.Size = new Size(98, 27);
            TxtMedia1.TabIndex = 3;
            // 
            // TxtMedia2
            // 
            TxtMedia2.Location = new Point(178, 26);
            TxtMedia2.Name = "TxtMedia2";
            TxtMedia2.PlaceholderText = "Número 2";
            TxtMedia2.Size = new Size(98, 27);
            TxtMedia2.TabIndex = 4;
            // 
            // TxtMedia3
            // 
            TxtMedia3.Location = new Point(333, 26);
            TxtMedia3.Name = "TxtMedia3";
            TxtMedia3.PlaceholderText = "Número 3";
            TxtMedia3.Size = new Size(98, 27);
            TxtMedia3.TabIndex = 5;
            // 
            // GpMedia
            // 
            GpMedia.BackColor = SystemColors.InactiveCaption;
            GpMedia.Controls.Add(BtLimpar);
            GpMedia.Controls.Add(LbResultadoMedia);
            GpMedia.Controls.Add(BtCalcularMedia);
            GpMedia.Controls.Add(TxtMedia1);
            GpMedia.Controls.Add(TxtMedia3);
            GpMedia.Controls.Add(TxtMedia2);
            GpMedia.Location = new Point(112, 158);
            GpMedia.Name = "GpMedia";
            GpMedia.Size = new Size(461, 137);
            GpMedia.TabIndex = 6;
            GpMedia.TabStop = false;
            // 
            // BtLimpar
            // 
            BtLimpar.BackColor = SystemColors.ActiveCaption;
            BtLimpar.Location = new Point(37, 83);
            BtLimpar.Name = "BtLimpar";
            BtLimpar.Size = new Size(76, 37);
            BtLimpar.TabIndex = 8;
            BtLimpar.Text = "Limpar";
            BtLimpar.UseVisualStyleBackColor = false;
            BtLimpar.Click += BtLimpar_Click;
            // 
            // LbResultadoMedia
            // 
            LbResultadoMedia.AutoSize = true;
            LbResultadoMedia.Location = new Point(302, 91);
            LbResultadoMedia.Name = "LbResultadoMedia";
            LbResultadoMedia.Size = new Size(0, 20);
            LbResultadoMedia.TabIndex = 7;
            // 
            // BtCalcularMedia
            // 
            BtCalcularMedia.BackColor = SystemColors.ActiveCaption;
            BtCalcularMedia.Location = new Point(188, 83);
            BtCalcularMedia.Name = "BtCalcularMedia";
            BtCalcularMedia.Size = new Size(76, 37);
            BtCalcularMedia.TabIndex = 6;
            BtCalcularMedia.Text = "Calcular";
            BtCalcularMedia.UseVisualStyleBackColor = false;
            BtCalcularMedia.Click += button1_Click;
            // 
            // BtFechar
            // 
            BtFechar.BackColor = Color.Red;
            BtFechar.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtFechar.ForeColor = SystemColors.ButtonHighlight;
            BtFechar.Location = new Point(595, 12);
            BtFechar.Name = "BtFechar";
            BtFechar.Size = new Size(72, 26);
            BtFechar.TabIndex = 7;
            BtFechar.Text = "Fechar";
            BtFechar.UseVisualStyleBackColor = false;
            BtFechar.Click += BtFechar_Click;
            // 
            // Media
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(679, 450);
            Controls.Add(BtFechar);
            Controls.Add(GpMedia);
            Controls.Add(label1);
            Controls.Add(BtVoltar2);
            Name = "Media";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Média";
            Load += Media_Load;
            GpMedia.ResumeLayout(false);
            GpMedia.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtVoltar2;
        private Label label1;
        private TextBox TxtMedia1;
        private TextBox TxtMedia2;
        private TextBox TxtMedia3;
        private GroupBox GpMedia;
        private Button BtCalcularMedia;
        private Label LbResultadoMedia;
        private Button BtLimpar;
        private Button BtFechar;
    }
}