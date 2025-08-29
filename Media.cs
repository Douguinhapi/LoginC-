using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estudo_Instramed42
{
    public partial class Media : Form
    {
        public Media()
        {
            InitializeComponent();
        }

        private void Media_Load(object sender, EventArgs e)
        {

        }
        private void BtVoltar3_Click(object sender, EventArgs e)
        {
        }

        private void BtVoltar3_Click_1(object sender, EventArgs e)
        {

        }
        private void BtVoltar2_Click(object sender, EventArgs e)
        {
            var voltar = new Pagina1();
            voltar.Show();
            this.Visible = false;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(TxtMedia1.Text);
            double num2 = double.Parse(TxtMedia2.Text);
            double num3 = double.Parse(TxtMedia3.Text);
            double resultado = (num1 + num2 + num3) / 3;
            LbResultadoMedia.Text = Convert.ToString($"O resultado é {resultado}");
        }

        private void BtLimpar_Click(object sender, EventArgs e)
        {
            TxtMedia1.Text = null;
            TxtMedia2.Text = null;
            TxtMedia3.Text = null;
            LbResultadoMedia.Text = null;
        }

        private void BtFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
