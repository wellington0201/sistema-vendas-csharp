namespace Exercicio_RegistrodeVenda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void TxtProduto_TextChanged(object sender, EventArgs e)
        {
            if (TxtProduto.Text == "1")
            {
                txtDescr.Text = "Tenis Allstar";
                txtValorUnit.Text = " 120,00";
                txtDesconto.Text = "8";

            }
            else if (TxtProduto.Text == "2")
            {
                txtDescr.Text = "Camisa Oficial";
                txtValorUnit.Text = "260,00";
                txtDesconto.Text = "15";
            }
            else if (TxtProduto.Text == "3")
            {
                txtDescr.Text = "Bola de Futebol";
                txtValorUnit.Text = "40,00";
                txtDesconto.Text = "5";
            }
            else
            {
                txtDescr.Text = "";
                txtValorUnit.Clear();
                txtDesconto.Clear();
            }
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double quantidade, vrUnit, vrTotal, vrLiquido = 0, desc;
            if (txtDescr.Text == "")
            {
                MessageBox.Show("O produto informado nao é valido.");
                MessageBox.Show("Selecione um produto para calcular o valor total.");
                return;
            }

            if (!double.TryParse(txtQuant.Text, out quantidade))
            {
                MessageBox.Show("O Valor do campo quantidade é invalido.");
                return;
            }

            if (!double.TryParse(txtValorUnit.Text, out vrUnit))
            {
                MessageBox.Show("O Valor do campo Valor Unitario é invalido.");
                return;
            }

            vrTotal = quantidade * vrUnit;
            txtValorTotal.Text = vrTotal.ToString("c");

            if (!double.TryParse(txtDesconto.Text, out desc))
            {
                MessageBox.Show("O Valor do campo Desconto é invalido.");
                return;
            }

            vrLiquido = vrTotal - (vrTotal * desc / 100);
            txtTotalLiquido.Text = vrLiquido.ToString("c");

        }

        private void btLimpar_Click(object sender, EventArgs e)
        {
            TxtProduto.Clear();
            txtDesconto.Clear();
            txtDescr.Clear();
            txtQuant.Clear();
            txtValorUnit.Clear();
            txtValorTotal.Clear();
            txtTotalLiquido.Clear();
            
        }
    }
}

















