using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppObjetos
{
    public class Pessoa
    {

        private string nome;
        private int idade;
        private string cpf;
        private string sexo;

        private DateTime date;
        public DateTime Nascimento
        {
            get { return date; }
            set { date = value; }
        }

        public string Nome
        {
            get { return nome; }
            set
            {
                if (value.Length == 0)
                    throw new ArgumentException("Insira os valores corretamente");

                nome = value;

            }
        }

        public string Cpf
        {
            get { return cpf; }
            set
            {
                if (value.Length != 11)
                {
                    throw new ArgumentException("CPF precisa ter 11 digitos!!!");
                }
                cpf = value;
            }
        }

        public string Sexo
        {
            get { return sexo; }
            set
            {
                if(value.Length == 0)
                  throw new ArgumentException("Insira os valores corretamente");
                sexo = value;
            }
        }

        public void SetIdade(int idade)
        {
            this.idade = idade;
        }

        public int GetIdade(int idade)
        {
            return this.idade;
        }

        public override string ToString()
        {
            return nome + "--" + date.ToString("dd/MM/yyyy") + "--" + cpf + "--" + Sexo;
        }
    }
}
