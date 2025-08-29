namespace Estudo_Instramed42
{
    partial class RegraDeTres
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
            SuspendLayout();
            // 
            // BtVoltar2
            // 
            BtVoltar2.BackColor = SystemColors.ActiveCaption;
            BtVoltar2.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtVoltar2.Location = new Point(12, 399);
            BtVoltar2.Name = "BtVoltar2";
            BtVoltar2.Size = new Size(86, 39);
            BtVoltar2.TabIndex = 0;
            BtVoltar2.Text = "Voltar";
            BtVoltar2.UseVisualStyleBackColor = false;
            BtVoltar2.Click += BtVoltar2_Click;
            // 
            // RegraDeTres
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(BtVoltar2);
            Name = "RegraDeTres";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegraDeTres";
            ResumeLayout(false);
        }

        #endregion

        private Button BtVoltar;
        private Button BtVoltar2;
    }
}