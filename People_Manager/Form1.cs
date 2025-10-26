namespace AppObjetos
{
    public partial class Form1 : Form
    {
        private List<Pessoa> ListPessoa = new List<Pessoa>();
        private Pessoa pessoaSelecionada;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            try
            {
                var pessoa = new Pessoa();

                pessoa.Nome = txtNome.Text;
                pessoa.Cpf = txtDocumento.Text;
                pessoa.Nascimento = dteNascimento.Value;
                pessoa.Sexo = cbSexo.Text;

                txtNome.Text = String.Empty;
                txtDocumento.Text = String.Empty;
                dteNascimento.Value = DateTime.Now;
                cbSexo.Text = String.Empty;

                ListPessoa.Add(pessoa);

                MostrarDados();


                lstHistorico.Columns[0].DisplayIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNome.Clear();
            txtDocumento.Clear();
            cbSexo.SelectedIndex = -1;
        }

        private void cbSexo_TextChanged(object sender, EventArgs e)
        {

        }

        private void MostrarDados()
        {
            lstHistorico.DataSource = null;
            lstHistorico.DataSource = ListPessoa;

            lstHistorico.Columns[0].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void Limpar()
        {
            txtNome.Clear();
            txtDocumento.Clear();
            cbSexo.SelectedIndex = -1;
        }

        private void lstHistorico_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
             pessoaSelecionada = ListPessoa[e.RowIndex];

            txtNome.Text = pessoaSelecionada.Nome;
            txtDocumento.Text = pessoaSelecionada.Cpf;
            dteNascimento.Value = pessoaSelecionada.Nascimento;
            cbSexo.Text = pessoaSelecionada.Sexo;

        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if(pessoaSelecionada != null)
            {
                pessoaSelecionada.Nome = txtNome.Text;
                pessoaSelecionada.Cpf = txtDocumento.Text;
                pessoaSelecionada.Nascimento = dteNascimento.Value;
                pessoaSelecionada.Sexo = cbSexo.Text;
                pessoaSelecionada = null;

                MostrarDados();
                Limpar();
            }

        }
    }
}