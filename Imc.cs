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
    public partial class Imc : Form
    {
        public Imc()
        {
            InitializeComponent();
        }

        private void Imc_Load(object sender, EventArgs e)
        {

        }
        private void BtVoltar2_Click(object sender, EventArgs e)
        {
            var voltar = new Pagina1();
            voltar.Show();
            this.Visible = false;
        }

        private void BtVoltar2_Click_1(object sender, EventArgs e)
        {
            var voltar = new Pagina1();
            voltar.Show();
            this.Visible = false;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtEnviar_Click(object sender, EventArgs e)
        {
            double peso = double.Parse(TxtPeso.Text);
            double altura = double.Parse(TxtAltura.Text);
            double alturaQuadrado = altura * altura; //Esse Round serve para arredondar um número
            double arredondado = Math.Round(alturaQuadrado, 2);

            double imc = peso / arredondado;

            LbImcResultado.Text = Convert.ToString($"Seu imc é: {imc}");
        }
    }
}
