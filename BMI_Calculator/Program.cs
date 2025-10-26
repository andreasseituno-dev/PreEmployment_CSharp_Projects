// See https://aka.ms/new-console-template for more information


float peso = 0;
float altura = 0;

string resposta1 = "0";
string resposta2 = "0";

do
{
  Console.Clear();
  Console.WriteLine("Boa, tarde! Favor, digite o seu peso (Kg):");
  peso = Convert.ToInt16(Console.ReadLine());
  Console.Clear();
  
  Console.WriteLine("Digite sua altura (cm), por favor  (ex: 183):");
  altura = Convert.ToInt16(Console.ReadLine());
  Console.Clear();
  
  Console.WriteLine("Sua altura é de " + altura / 100 + " m, e seu peso é de " + peso + " Kg");
  Console.WriteLine("As informações estão corretas? \nY= Sim\nN= Não");
  resposta1 = Console.ReadLine();
  Console.Clear();
  
  float IMC = peso / (altura/100 * altura/100);

    if(resposta1 == "Y") { 
  Console.WriteLine("De acordo com meus calculos, seu IMC é de: " + IMC + "\nSendo assim você é considerado como: ");
        if (IMC < 18.5)
        {
            Console.WriteLine("Magro(a) ");
        }
        else if (IMC < 25)
        {
            Console.WriteLine("Peso Normal");
        }

        else if (IMC < 30)
        {
            Console.WriteLine("Sobrepeso");
        }

        else if (IMC < 40)
        {
            Console.WriteLine("Obesidade");
        }

        else
        {
            Console.WriteLine("Obesidade Grave");
        }
    }
   
    Console.ReadLine();
    Console.WriteLine("Deseja refazer o teste?\nY= Sim\nN= Não");
    resposta2 = Console.ReadLine();
      
} while (resposta2 == "Y");