using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora2._0
{
    public enum TipoOperacao
    {
        Nenhuma,
        Adicao,
        Subtracao,
        Multiplicacao,
        Divisao,
        Porcentagem,
        Igual

    }
    public class OperacaoAritmetica
    {
        public bool bBloquear = false;
        public decimal nPrimeiroValor { get; set; }
        public decimal nSegundoValor { get; set; }
        public decimal nResultado { get; set; }
        public TipoOperacao tipoOperacao { get; set; }
        public OperacaoAritmetica() { }

        public string ReceberSinal()
        {
            string cSinal = "?";

            switch (tipoOperacao)
            {
                case TipoOperacao.Adicao:
                    {
                       cSinal = "+";
                        break;
                    }
                case TipoOperacao.Subtracao:
                    {
                       cSinal = "-";
                        break;
                    }

                case TipoOperacao.Multiplicacao:
                    {
                        cSinal = "*";
                        break;
                    }

                case TipoOperacao.Divisao:
                    {
                        cSinal = "/";
                        break;
                    }

                case TipoOperacao.Porcentagem:
                    {
                        cSinal = "%";
                        break;
                    }

                case TipoOperacao.Igual:
                    {
                        cSinal = "=";
                        break;
                    }
            }
            
            return cSinal;
        }

        public void Calcular()
        {
            decimal nResult = nSegundoValor;

            switch (tipoOperacao)
            {
                case TipoOperacao.Adicao:
                    {
                        nResult = nPrimeiroValor + nSegundoValor;
                        break;
                    }

                case TipoOperacao.Subtracao:
                    {
                        nResult = nPrimeiroValor - nSegundoValor;
                        break;
                    }

                case TipoOperacao.Multiplicacao:
                    {
                        nResult = nPrimeiroValor * nSegundoValor;
                        break;
                    }

                case TipoOperacao.Divisao:
                    {
                        if (nSegundoValor != 0) {
                            nResult = nPrimeiroValor / nSegundoValor;
                        }
                        else { } 
                        break;
                    }

                case TipoOperacao.Porcentagem:
                    {
                        nResult = (nPrimeiroValor / 100) * nSegundoValor;
                        break;
                    }
            }         
            nResultado = Math.Round ( nResult, 5);

        }

        public void Bloquear(bool bBloqueio)
        {
            bBloquear = bBloqueio;
        }
    }
}
