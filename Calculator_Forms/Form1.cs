using static System.Net.Mime.MediaTypeNames;

namespace Calculadora1._0
{
    public partial class Calculadora1 : Form
    {
        public Calculadora1()
        {
            InitializeComponent();
        }

        public string Calculo(float nPrimeiroNumero, float nSegundoNumero, string Operador)
        { 
            

                switch (Operador)
                {
                    case "1":
                        return (nPrimeiroNumero + nSegundoNumero).ToString();
    

                    case "2":
                        return (nPrimeiroNumero - nSegundoNumero).ToString();
                     

                    case "3":
                        return (nPrimeiroNumero * nSegundoNumero).ToString();
                

                    case "4":
                        if (nSegundoNumero == 0)
                        {
                            MessageBox.Show("Você não pode dividir por 0");
                        return "[ERRO]";
                        }
                        else
                        {
                            return (nPrimeiroNumero / nSegundoNumero).ToString();
              
                        }

                }
                return "0";
            }
        


        private void Somando(object sender, EventArgs e)
        {
            string nResultado = Calculo(float.Parse(txtPrimeiroNumero.Text), float.Parse(txtSegundoNumero.Text), "1");
            txtResultado.Text = nResultado.ToString();
        }

        private void Subtraindo(object sender, EventArgs e)
        {
            string nResultado = Calculo(float.Parse(txtPrimeiroNumero.Text), float.Parse(txtSegundoNumero.Text), "2");
            txtResultado.Text = nResultado.ToString();
        }

        private void Multiplicando(object sender, EventArgs e)
        {
            string nResultado = Calculo(float.Parse(txtPrimeiroNumero.Text), float.Parse(txtSegundoNumero.Text), "3");
            txtResultado.Text = nResultado.ToString();
        }

        private void Dividindo(object sender, EventArgs e)
        {
            string nResultado = Calculo(float.Parse(txtPrimeiroNumero.Text), float.Parse(txtSegundoNumero.Text), "4");
            txtResultado.Text = nResultado.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void txtPrimeiroNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 08 && (e.KeyChar != ',') && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }

        private void txtSegundoNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 08 && (e.KeyChar != ',') && (e.KeyChar != '-') )
            {
                e.Handled = true;
            }
        }
    }
}