using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora2._0
{
    public partial class FormLista : Form
    {
        public FormLista()
        {
            InitializeComponent();
        }

        private void FormLista_Load(object sender, EventArgs e)
        {

        }

        public void MostrarHistorico(List <string> historico)
        {
            lstHistorico.DataSource = historico;
        }
    }
}
