while (true)
{
    Console.Clear();

    Console.WriteLine("-----------------------------------------");
    Console.WriteLine("Calculadora Tabajara 2025");
    Console.WriteLine("-----------------------------------------");
    Console.WriteLine("1 - Somar");
    Console.WriteLine("2 - Subtrair");
    Console.WriteLine("3 - Multiplicar");
    Console.WriteLine("4 - Dividir");
    Console.WriteLine("5 - Tabuada");
    Console.WriteLine("6 - Sair");
    Console.WriteLine("-----------------------------------------");

    Console.Write("Escolha uma opção: ");
    string opcao = Console.ReadLine().ToUpper();

    if (opcao == "6")
        break;

    if (opcao == "5")
    {
        Console.Write("Qual numero voce quer fazer a tabuada?");
        
        int numerodigitado = Convert.ToInt32 (Console.ReadLine( ));
        
        for(int contador = 0; contador <= 10; contador++)
        {
        System.Console.WriteLine($" {numerodigitado} x {contador} = {numerodigitado * contador}");;
        }
        Console.ReadLine();
        continue;
    }
    Console.Write("Digite o primeiro número: ");
    decimal numero1 = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Digite o segundo número: ");
    decimal numero2 = Convert.ToDecimal(Console.ReadLine());

    decimal resultado = 0;

    switch (opcao)
    {
        case "1":
            resultado = numero1 + numero2;
            break;
        case "2":
            resultado = numero1 - numero2;
            break;
        case "3":
            resultado = numero1 * numero2;
            break;
        case "4":
            if (numero2 == 0)
            {
                Console.WriteLine("Erro: Não é possível dividir por zero.");
                Console.ReadLine();
                continue;
            }
            resultado = numero1 / numero2;
            break;
        default:
            Console.WriteLine("Opção inválida!");
            Console.ReadLine();
            continue;
    }

    Console.WriteLine($"Resultado: {resultado}");
    Console.ReadLine();
}