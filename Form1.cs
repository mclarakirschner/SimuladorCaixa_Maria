namespace WinFormsApp_Prova
{
    public partial class Form1 : Form
    {
        decimal saldo = 0;
        string extrato = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void lblSaldo_Click(object sender, EventArgs e)
        {

        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            decimal valor;

            if (!decimal.TryParse(txbValor.Text, out valor)) //tryparse --> converte
            {
                MessageBox.Show(" Digite um valor válido!");
                return;
            }

            string descricao = txbNome.Text;
            string data = txbData.Text;

            string linha = data + ";" + descricao + ";" + valor + "; Credito";

            saldo += valor;

            valor = +valor;

            lblSaldo.Text = "R$" + saldo.ToString();

            extrato += linha + Environment.NewLine;

            txbValor.Text = ("");
            txbData.Text = ("");
            txbNome.Text = ("");

        }

        private void btnDebito_Click(object sender, EventArgs e)
        {
            decimal valor;

            if (!decimal.TryParse(txbValor.Text, out valor))
            {
                MessageBox.Show(" Digite um valor válido!");
                return;
            }

            string descricao = txbNome.Text;
            string data = txbData.Text;

            string linha = data + ";" + descricao + ";" + valor + "; Debito";

            valor = -valor;

            saldo += valor;

            lblSaldo.Text = "R$" + saldo.ToString();

            extrato += linha + Environment.NewLine;

            txbValor.Text = ("");
            txbData.Text = ("");
            txbNome.Text = ("");

        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            StreamWriter streamWriter = new StreamWriter("C:\\Users\\Aluno\\Downloads\\extrato.csv");

            streamWriter.WriteLine(extrato);
            streamWriter.WriteLine("Saldo final : " + saldo.ToString("C"));

            streamWriter.Close();

            MessageBox.Show(" Extrato enviado com sucesso! ");
        }
    }
}
