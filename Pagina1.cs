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
    public partial class Pagina1 : Form
    {
        public Pagina1()
        {
            InitializeComponent();
        }

        private void Bt1Pagina1_Click(object sender, EventArgs e)
        {
            var media = new Media();
            media.Show();
            this.Visible = false;
        }

        private void Bt2Pagina1_Click(object sender, EventArgs e)
        {
            var regra3 = new RegraDeTres();
            regra3.Show();
            this.Visible = false;
        }

        private void Bt3Pagina1_Click(object sender, EventArgs e)
        {
            var imc = new Imc();
            imc.Show();
            this.Visible = false;
        }
    }
}
