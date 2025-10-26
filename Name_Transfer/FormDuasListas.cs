using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ivan_Parte
{
    public partial class FormDuasListas : Form
    {
        List<string> Lista1 = new List<string>();
        List<string> Lista2 = new List<string>();

        public FormDuasListas()
        {
            InitializeComponent();
        }

        private void FormDuasListas_Load(object sender, EventArgs e)
        {
            Lista1.Add("Izabela");
            Lista1.Add("Kaue");
            Lista1.Add("Guilherme");
            Lista1.Add("Diogo");
            Lista1.Add("Lucas");
            Lista1.Add("Manuella");
            Lista1.Add("Henry");
            Lista1.Add("André");
            Lista1.Add("Nicolas");
            Lista1.Add("Ana");

            Atualizar();

            var selecionado = Lista1[lstLista1.SelectedIndex];
       
        }

        private void Atualizar()
        {
            lstLista1.DataSource = null;
            lstLista2.DataSource = null;

            lstLista1.DataSource = Lista1;
            lstLista2.DataSource = Lista2;
        }


        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (lstLista1.SelectedIndex >= 0) {
                var selecionado = Lista1[lstLista1.SelectedIndex];

                
                Lista1.Remove(selecionado);
                Lista2.Add(selecionado);

                Atualizar();
            }
            else
            {
               
            }

        }
        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (lstLista2.SelectedIndex >= 0)
            {
                var selecionado = Lista2[lstLista2.SelectedIndex];

                Lista2.Remove(selecionado);
                Lista1.Add(selecionado);

                Atualizar();
            }
            else
            {

            }


        }

        private void btnAdicionarTodos_Click(object sender, EventArgs e)
        {
            //foreach (var item in Lista1)
            //{
            //
            // Lista2.Add(item);
            //}

            Lista2.AddRange(Lista1);

            Lista1.Clear();
            Atualizar();
        }

        private void btnRemoverTodos_Click(object sender, EventArgs e)
        {

            //foreach (var item in Lista2)
            //{
            //    Lista1.Add(item);
            //}

            Lista1.AddRange(Lista2);

            Lista2.Clear();
            Atualizar();
        }
    }
}
