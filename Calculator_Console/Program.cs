// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

/*
string nome;
Console.WriteLine("Digite seu nome");
nome = Console.ReadLine();

Console.Clear();

Console.WriteLine("Meu nome é " + nome);
*/

/*
string nome;
int idade;
string endereco;
string nomemae;
int idademae;

Console.WriteLine("Digite ordenadamente as seguintes informações:");
Console.WriteLine("Nome, Idade, Endereço, Nome da Mãe e Idade da mãe");

 nome = Console.ReadLine();
idade = Convert.ToInt16(Console.ReadLine());
endereco = Console.ReadLine();
nomemae = Console.ReadLine();
idademae = Convert.ToInt16(Console.ReadLine());

Console.Clear();

Console.WriteLine("Seja bem vindo " + nome);
Console.WriteLine("O registro indica que você tem " + idade + " anos, e mora na " + endereco);
Console.WriteLine("O nome da sua mãe é " + nomemae + " que tem " + idademae + " anos");
Console.WriteLine("As informações estão corretas?");
*/

int operador = 0;
int soma = 0, sub = 0, multi = 0, divi = 0;
int numero1 = 0, numero2 = 0;
string condicao;

do
{
    Console.Clear();

    Console.WriteLine("Digite o primeiro número");
    numero1 = Convert.ToInt16(Console.ReadLine());

    Console.Clear();
    Console.WriteLine("Digite o segundo número");
    numero2 = Convert.ToInt16(Console.ReadLine());

    Console.Clear();
    Console.WriteLine("Digite o Operador que deseja:\nSoma = 1\nSubtração = 2\nMultiplicação = 3\nDivisão = 4");
    operador = Convert.ToInt16(Console.ReadLine());

    Console.Clear();

    soma = (numero1 + numero2);
    sub = (numero1 - numero2);
    multi = (numero1 * numero2);

    if (numero2 == 0 || operador < 0 || operador > 4)
    {
        Console.WriteLine("[ERRO] Digite os valores corretamente");
    }

    else if (operador == 1)
    {
        Console.WriteLine(numero1 + " + " + numero2 + " = " + soma);
    }

    else if (operador == 2)
    {
        Console.WriteLine(numero1 + "-" + numero2 + "=" + sub);
    }

    else if (operador == 3)
    {
        Console.WriteLine(numero1 + " x " + numero2 + " = " + multi);
    }

    else if (operador == 4 && numero2 != 0)
    {
        divi = (numero1 / numero2);
        Console.WriteLine(numero1 + " / " + numero2 + " = " + divi);
    }

    Console.WriteLine("\n\nDeseja refazer a conta?\nY = Sim\nN = Não");
    condicao = Console.ReadLine();
}
while (condicao == "Y");

