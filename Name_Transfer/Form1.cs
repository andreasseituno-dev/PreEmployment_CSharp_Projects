namespace Ivan_Parte
{
    public partial class Form1 : Form
    {
        List<string> lista1 = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lista1.Add("Item 1");
            lista1.Add("Item 2");
            lista1.Add("Item 3");

            lstLista1.DataSource = lista1;
        }
    }
}