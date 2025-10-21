int opcao = -1;
double num1, num2;

while (opcao != 0)
{


    Console.WriteLine("--------------------------------------");
    Console.WriteLine("       Bem-vindo a calculadora        ");
    Console.WriteLine("--------------------------------------");
    Console.WriteLine("Escolha uma das operacoes:            ");
    Console.WriteLine("1 - Soma :                            ");
    Console.WriteLine("2 - Subtrair :                        ");
    Console.WriteLine("3 - Multiplicar :                     ");
    Console.WriteLine("4 - Dividir :                         ");
    Console.WriteLine("0 - Sair :                            ");
    Console.WriteLine("--------------------------------------");

    opcao = int.Parse(Console.ReadLine());


    if (opcao == 0)

    {
        Console.WriteLine("Saindo...");
    }

    else
    {
        if (opcao < 0 || opcao > 4)
        {
            Console.WriteLine("Opção inválida!");
            break;
        }
    }
    
    

    Console.Write("Digite o primeiro número: ");
    num1 = double.Parse(Console.ReadLine());

    Console.Write("Digite o segundo número: ");
    num2 = double.Parse(Console.ReadLine());

    double resultado = 0;

    switch (opcao)
    {
        case 1:
            resultado = Soma(num1, num2);
            Console.WriteLine($"Resultado da soma: {resultado}");
            break;

        case 2:
            resultado = Subtracao(num1, num2);
            Console.WriteLine($"Resultado da subtracao: {resultado}");
            break;

        case 3:
            resultado = Multiplicacao(num1, num2);
            Console.WriteLine($"Resultado da multiplicacao: {resultado}");
            break;

        case 4:
            if (num2 == 0)
            {
                Console.WriteLine("Erro: Zero não é permitida!");
            }
            else
            {
                resultado = Divisao(num1, num2);
                Console.WriteLine($"Resultado da divisao: {resultado}");
            }
            break;
    }
}


double Soma(double soma1, double soma2)
{
    return soma1 + soma2;
}

double Subtracao(double subtracao1, double subtracao2)
{
    return subtracao1 - subtracao2;
}

double Multiplicacao(double multiplicacao1, double multiplicacao2)
{
    return multiplicacao1 * multiplicacao2;
}

double Divisao(double divisao1, double divisao2)
{
    return divisao1 / divisao2;
}
