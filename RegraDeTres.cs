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
    public partial class RegraDeTres : Form
    {
        public RegraDeTres()
        {
            InitializeComponent();
        }

        private void BtVoltar_Click(object sender, EventArgs e)
        {

        }

        private void BtVoltar2_Click(object sender, EventArgs e)
        {
            var voltar = new Pagina1();
            voltar.Show();
            this.Visible = false;
        }
    }
}
