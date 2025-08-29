namespace Estudo_Instramed42
{
    partial class Imc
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
            TxtPeso = new TextBox();
            TxtAltura = new TextBox();
            LbTituloImc = new Label();
            LbImcResultado = new Label();
            LbPesoImc = new Label();
            label1 = new Label();
            label2 = new Label();
            BtLimpar2 = new Button();
            BtEnviar = new Button();
            SuspendLayout();
            // 
            // BtVoltar2
            // 
            BtVoltar2.BackColor = SystemColors.ActiveCaption;
            BtVoltar2.Font = new Font("Stencil", 9F);
            BtVoltar2.Location = new Point(12, 400);
            BtVoltar2.Name = "BtVoltar2";
            BtVoltar2.Size = new Size(87, 38);
            BtVoltar2.TabIndex = 2;
            BtVoltar2.Text = "Voltar";
            BtVoltar2.UseVisualStyleBackColor = false;
            BtVoltar2.Click += BtVoltar2_Click_1;
            // 
            // TxtPeso
            // 
            TxtPeso.Location = new Point(61, 135);
            TxtPeso.Name = "TxtPeso";
            TxtPeso.Size = new Size(257, 27);
            TxtPeso.TabIndex = 3;
            // 
            // TxtAltura
            // 
            TxtAltura.Location = new Point(61, 227);
            TxtAltura.Name = "TxtAltura";
            TxtAltura.Size = new Size(257, 27);
            TxtAltura.TabIndex = 4;
            // 
            // LbTituloImc
            // 
            LbTituloImc.AutoSize = true;
            LbTituloImc.Font = new Font("Stencil", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LbTituloImc.Location = new Point(42, 38);
            LbTituloImc.Name = "LbTituloImc";
            LbTituloImc.Size = new Size(300, 33);
            LbTituloImc.TabIndex = 5;
            LbTituloImc.Text = "Calculadora de Imc";
            LbTituloImc.Click += label1_Click;
            // 
            // LbImcResultado
            // 
            LbImcResultado.AutoSize = true;
            LbImcResultado.Location = new Point(134, 313);
            LbImcResultado.Name = "LbImcResultado";
            LbImcResultado.Size = new Size(112, 20);
            LbImcResultado.TabIndex = 6;
            LbImcResultado.Text = "Seu imc é tanto";
            // 
            // LbPesoImc
            // 
            LbPesoImc.AutoSize = true;
            LbPesoImc.Location = new Point(109, 342);
            LbPesoImc.Name = "LbPesoImc";
            LbPesoImc.Size = new Size(160, 20);
            LbPesoImc.TabIndex = 7;
            LbPesoImc.Text = "Você está tata do peso";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 112);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 8;
            label1.Text = "Digite seu peso: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 204);
            label2.Name = "label2";
            label2.Size = new Size(125, 20);
            label2.TabIndex = 9;
            label2.Text = "Digite sua altura: ";
            label2.Click += label2_Click;
            // 
            // BtLimpar2
            // 
            BtLimpar2.BackColor = SystemColors.ActiveCaption;
            BtLimpar2.Font = new Font("Stencil", 9F);
            BtLimpar2.Location = new Point(283, 400);
            BtLimpar2.Name = "BtLimpar2";
            BtLimpar2.Size = new Size(87, 38);
            BtLimpar2.TabIndex = 10;
            BtLimpar2.Text = "Limpar";
            BtLimpar2.UseVisualStyleBackColor = false;
            // 
            // BtEnviar
            // 
            BtEnviar.BackColor = Color.DodgerBlue;
            BtEnviar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtEnviar.ForeColor = SystemColors.ButtonHighlight;
            BtEnviar.Location = new Point(153, 269);
            BtEnviar.Name = "BtEnviar";
            BtEnviar.Size = new Size(75, 31);
            BtEnviar.TabIndex = 11;
            BtEnviar.Text = "Enviar";
            BtEnviar.UseVisualStyleBackColor = false;
            BtEnviar.Click += BtEnviar_Click;
            // 
            // Imc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(382, 450);
            Controls.Add(BtEnviar);
            Controls.Add(BtLimpar2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(LbPesoImc);
            Controls.Add(LbImcResultado);
            Controls.Add(LbTituloImc);
            Controls.Add(TxtAltura);
            Controls.Add(TxtPeso);
            Controls.Add(BtVoltar2);
            Name = "Imc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Imc";
            Load += Imc_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtVoltar2;
        private TextBox TxtPeso;
        private TextBox TxtAltura;
        private Label LbTituloImc;
        private Label LbImcResultado;
        private Label LbPesoImc;
        private Label label1;
        private Label label2;
        private Button BtLimpar2;
        private Button BtEnviar;
    }
}