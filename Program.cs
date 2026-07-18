int operacao = 0;
string? resposta;
do
{
Console.WriteLine("===== BEM-VINDO A CALCULADORA DIGITAL =====");
Console.WriteLine("1- Adiçao");
Console.WriteLine("2- Subtraçao");
Console.WriteLine("3- Multiplicaçao");
Console.WriteLine("4- Divisao");
try
{
    Console.WriteLine("Escolha Uma Operação");
     operacao = int.Parse(Console.ReadLine()!);
     Console.WriteLine("Digite Dois Numeros:");
     double num1 = int.Parse(Console.ReadLine()!);
     double num2 = int.Parse(Console.ReadLine()!);
 switch (operacao)
{
        case 1:
            {
                Console.WriteLine("Voce Escolheu Adiçao!");
                 Console.WriteLine($"Resultado: {num1 + num2}");
                 break;
            }
            case 2:
            {
                 Console.WriteLine("Voce Escolheu Subtraçao");
                  Console.WriteLine($"Resultado: {num1 - num2}");
                  break;
            }
            case 3:
            {
                Console.WriteLine("Voce Escolheu Multiplicaçao");
                Console.WriteLine($"Resultado: {num1 * num2}");
                break;
            }
            case 4:
            {
                Console.WriteLine("Voce Escolheu Divisao");
                if (num2 != 0)
                {
                    Console.WriteLine($"Resultado: {num1 / num2}");
                }
                else
                {
                    Console.WriteLine("Nao da para dividir por zero");
                }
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
