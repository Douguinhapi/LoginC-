namespace Estudo_Instramed42
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void GpLogin_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtLogar_Click(object sender, EventArgs e)
        {
            if (TxtUsuario.Text.Equals("douglas") && TxtSenha.Text.Equals("123"))
            {
                var pagina1 = new Pagina1();
                pagina1.Show();
                this.Visible = false;
            }
            else
            {
                MessageBox.Show("Senha ou usuário incorretos", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
