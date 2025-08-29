namespace Estudo_Instramed42
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            GpLogin = new GroupBox();
            BtLogar = new Button();
            label2 = new Label();
            TxtSenha = new TextBox();
            TxtUsuario = new TextBox();
            LbSenha = new Label();
            LbUsuario = new Label();
            GpLogin.SuspendLayout();
            SuspendLayout();
            // 
            // GpLogin
            // 
            GpLogin.BackColor = SystemColors.InactiveCaption;
            GpLogin.Controls.Add(BtLogar);
            GpLogin.Controls.Add(label2);
            GpLogin.Controls.Add(TxtSenha);
            GpLogin.Controls.Add(TxtUsuario);
            GpLogin.Controls.Add(LbSenha);
            GpLogin.Controls.Add(LbUsuario);
            GpLogin.Location = new Point(68, 70);
            GpLogin.Name = "GpLogin";
            GpLogin.Size = new Size(442, 302);
            GpLogin.TabIndex = 0;
            GpLogin.TabStop = false;
            GpLogin.Enter += GpLogin_Enter;
            // 
            // BtLogar
            // 
            BtLogar.BackColor = SystemColors.GradientActiveCaption;
            BtLogar.Font = new Font("Stencil", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtLogar.Location = new Point(187, 253);
            BtLogar.Name = "BtLogar";
            BtLogar.Size = new Size(77, 29);
            BtLogar.TabIndex = 6;
            BtLogar.Text = "Logar";
            BtLogar.UseVisualStyleBackColor = false;
            BtLogar.Click += BtLogar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(187, 36);
            label2.Name = "label2";
            label2.Size = new Size(77, 27);
            label2.TabIndex = 5;
            label2.Text = "Login";
            label2.Click += label2_Click;
            // 
            // TxtSenha
            // 
            TxtSenha.Location = new Point(187, 190);
            TxtSenha.Name = "TxtSenha";
            TxtSenha.Size = new Size(154, 27);
            TxtSenha.TabIndex = 3;
            // 
            // TxtUsuario
            // 
            TxtUsuario.Location = new Point(187, 117);
            TxtUsuario.Name = "TxtUsuario";
            TxtUsuario.Size = new Size(154, 27);
            TxtUsuario.TabIndex = 2;
            // 
            // LbSenha
            // 
            LbSenha.AutoSize = true;
            LbSenha.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LbSenha.Location = new Point(110, 195);
            LbSenha.Name = "LbSenha";
            LbSenha.Size = new Size(64, 18);
            LbSenha.TabIndex = 1;
            LbSenha.Text = "Senha: ";
            // 
            // LbUsuario
            // 
            LbUsuario.AutoSize = true;
            LbUsuario.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LbUsuario.Location = new Point(94, 122);
            LbUsuario.Name = "LbUsuario";
            LbUsuario.Size = new Size(80, 18);
            LbUsuario.TabIndex = 0;
            LbUsuario.Text = "Usuário: ";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(575, 450);
            Controls.Add(GpLogin);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            GpLogin.ResumeLayout(false);
            GpLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox GpLogin;
        private TextBox TxtSenha;
        private TextBox TxtUsuario;
        private Label LbSenha;
        private Label LbUsuario;
        private Label label2;
        private Button BtLogar;
    }
}
