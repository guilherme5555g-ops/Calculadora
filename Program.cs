int operacao = 0;
string? resposta;
double num1;
double num2;
do
{
     MostrarMenu();
try
{
     switch (operacao)
{
        case 1:
            {
                Somar();
                 break;
            }
            case 2:
            {
                 Subtrair();
                  break;
            }
            case 3:
            {
               Multiplicar();
                break;
            }
            case 4:
            {
                Dividir();
                break;
            }
            case 5:
                {
                    Potencia();
                    break;
                }
                case 6:
                {
                    RaizQuadrada();
                    break;
                }
            default:
            {
                Console.WriteLine("Opçao Invalida");
                break;
            }
    }


}
catch
{
    Console.WriteLine("Entrada Invalida. Apenas Numeros!");
}
Console.WriteLine("Deseja Realizar Outra Operaçao?");
 resposta = Console.ReadLine()!.ToLower();
}
while (resposta == "sim" );

 Console.WriteLine("Obrigado por Utilizar a Calculadora Digital!! ");
void MostrarMenu()
{
 Console.WriteLine("===== BEM-VINDO A CALCULADORA DIGITAL =====");
Console.WriteLine("Escolha Uma Operação");
Console.WriteLine("1- Adiçao");
Console.WriteLine("2- Subtraçao");
Console.WriteLine("3- Multiplicaçao");
Console.WriteLine("4- Divisao");
Console.WriteLine("5- Potenciaçao");
Console.WriteLine("6- Raiz Quadrada");
  operacao = int.Parse(Console.ReadLine()!);

}
 void Somar()
{
     Console.WriteLine("Voce Escolheu Adiçao!");
    Console.WriteLine("Digite o primeiro numero:");
         num1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Digite o segundo numero:");
         num2 = int.Parse(Console.ReadLine()!);
     Console.WriteLine($"Resultado: {num1 + num2}");
}
void Subtrair()
    {
Console.WriteLine("Voce Escolheu Subtraçao!");
Console.WriteLine("Digite o primeiro numero:");
         num1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Digite o segundo numero:");
         num2 = int.Parse(Console.ReadLine()!);
  Console.WriteLine($"Resultado: {num1 - num2}");
    }
void Multiplicar()
{
     Console.WriteLine("Voce Escolheu Multiplicaçao!");
     Console.WriteLine("Digite o primeiro numero:");
         num1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Digite o segundo numero:");
         num2 = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"Resultado: {num1 * num2}");
}
void Dividir()
{
    Console.WriteLine("Voce Escolheu Divisao!");
    Console.WriteLine("Digite o primeiro numero:");
         num1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Digite o segundo numero:");
         num2 = int.Parse(Console.ReadLine()!);
     if (num2 != 0)
       {
      Console.WriteLine($"Resultado: {num1 / num2}");
      }
     else
     {
     Console.WriteLine("Nao da para dividir por zero");
      }
}
void Potencia()
{
    Console.WriteLine("Voce Escolheu Potencia!");
    Console.WriteLine("Digite o primeiro numero:");
         num1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Digite o segundo numero:");
         num2 = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"Resultado:{Math.Pow(num1,num2)}");
}
void RaizQuadrada()
{
    Console.WriteLine("Voce Escolheu Raiz Quadrada!");
    Console.WriteLine("Digite um numero:");
         num1 = int.Parse(Console.ReadLine()!);
     Console.WriteLine($"Resultado:{Math.Sqrt(num1)}");

}