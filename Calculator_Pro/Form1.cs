namespace Calculadora2._0
{
    public partial class Calculadora : Form
    {

        List<string> lstHistorico = new List<string> ();

        OperacaoAritmetica operacao = new OperacaoAritmetica();


        public Calculadora()
        {
            InitializeComponent();
        }

        #region Texto
        private void AtualizaTxtDigitado(string cNumero)
        {
            if (txtDigitado.Text.Length > 13) { }
            else
            {
                txtDigitado.Text += cNumero;
                txtDigitado.ForeColor = Color.Black;
                txtDigitado.Font = new Font("Arial", 25F, System.Drawing.FontStyle.Regular);
            }
        }
        #endregion

        #region nBotões
        private void btn0_Click(object sender, EventArgs e)
        {
            Atualizar("0");
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            Atualizar("1");
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            Atualizar("2");
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            Atualizar("3");
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            Atualizar("4");
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            Atualizar("5");
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            Atualizar("6");
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            Atualizar("7");
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            Atualizar("8");
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            Atualizar("9");
        }    

        private void btnVirgula_Click(object sender, EventArgs e)
        {
            if (txtDigitado.Text.Length > 0)
            {
                if (!txtDigitado.Text.Contains(","))
                {
                    Atualizar(",");
                }
                else
                {

                }
            }
            else
            {
               
            }
        }

        private void Atualizar(string simbolo)
        {
            if (operacao.bBloquear) { }
            else
            {
                AtualizaTxtDigitado(simbolo);
            }
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            operacao.Bloquear(false);
            operacao.nPrimeiroValor = 0;
            operacao.nSegundoValor = 0;
            txtDigitado.Clear();
            txtHistorico.Clear();
        }

        #endregion

        #region Operadores

        #region Simples
        private void btnMais_Click(object sender, EventArgs e)
        {
            if (!txtDigitado.Text.Contains("="))
            {
                MostrarResultado(TipoOperacao.Adicao);
            }
            else
            {
                MostrarResultado2(TipoOperacao.Adicao);
            }
           
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (!txtDigitado.Text.Contains("="))
            {
                MostrarResultado(TipoOperacao.Subtracao);
            }
            else
            {
                MostrarResultado2(TipoOperacao.Subtracao);
            }
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            if (!txtDigitado.Text.Contains("="))
            {
                MostrarResultado(TipoOperacao.Divisao);
            }
            else
            {
                MostrarResultado2(TipoOperacao.Divisao);
            }
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            if (!txtDigitado.Text.Contains("="))
            {
                MostrarResultado(TipoOperacao.Multiplicacao);
            }
            else
            {
                MostrarResultado2(TipoOperacao.Multiplicacao);
            }
        }

        private void btnPorcentagem_Click(object sender, EventArgs e)
        {
            if (!txtDigitado.Text.Contains("="))
            {
                MostrarResultado(TipoOperacao.Porcentagem);
            }
            else
            {
                MostrarResultado2(TipoOperacao.Porcentagem);
            }
        }

        #endregion

        #region Complexos
        private void MostrarResultado(TipoOperacao tipoOperacao)
        {
            if (txtDigitado.Text == "" || operacao.bBloquear) { }

            else
            {
                operacao.tipoOperacao = tipoOperacao;

                operacao.nPrimeiroValor = Convert.ToDecimal(txtDigitado.Text);
                txtDigitado.Clear();

                txtHistorico.Text = operacao.nPrimeiroValor.ToString() + operacao.ReceberSinal();

                operacao.Bloquear(false);
            }

        }
        private void MostrarResultado2(TipoOperacao tipoOperacao)
        {
            operacao.tipoOperacao = tipoOperacao;

            operacao.nPrimeiroValor = operacao.nResultado;
            txtDigitado.Clear();

            txtHistorico.Text = operacao.nPrimeiroValor.ToString() + operacao.ReceberSinal();

            operacao.Bloquear(false);
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (txtDigitado.Text == "" || operacao.bBloquear) { }

            else
            {
                operacao.nSegundoValor = Convert.ToDecimal(txtDigitado.Text);

                operacao.Calcular();
                txtHistorico.Clear();

                txtDigitado.Text = operacao.nPrimeiroValor.ToString() + operacao.ReceberSinal() + operacao.nSegundoValor.ToString() + " = " + operacao.nResultado.ToString();

                if (operacao.ReceberSinal() == "/" && operacao.nSegundoValor == 0)
                {
                    txtDigitado.Text = "Não é possível divir por 0";
                    txtDigitado.ForeColor = Color.Red;
                    txtDigitado.Font = new Font("Arial", 18F, System.Drawing.FontStyle.Regular);
                }

                else if (operacao.nResultado.ToString().Length > 14)
                {
                    txtDigitado.Text = "Numero muito grande!";
                    txtDigitado.ForeColor = Color.Red;
                    txtDigitado.Font = new Font("Arial", 18F, System.Drawing.FontStyle.Regular);
                }

                else if (operacao.nPrimeiroValor.ToString().Length + operacao.nSegundoValor.ToString().Length + operacao.nResultado.ToString().Length > 18)
                {
                    txtDigitado.ForeColor = Color.DarkGray;
                    txtDigitado.Font = new Font("Arial", 13F, System.Drawing.FontStyle.Regular);
                }

                else if ((operacao.nPrimeiroValor.ToString()).Length + (operacao.nSegundoValor.ToString()).Length + (operacao.nResultado.ToString()).Length > 11)
                {
                    txtDigitado.ForeColor = Color.DarkGray;
                    txtDigitado.Font = new Font("Arial", 18F, System.Drawing.FontStyle.Regular);
                }

                operacao.Bloquear(true);

                lstHistorico.Add(txtDigitado.Text);
            }
        }

        #endregion

        #endregion

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            new FormLista().ShowDialog();

            var frm = new FormLista();
            frm.MostrarHistorico(lstHistorico);
            frm.ShowDialog();

        }
    }
}