Console.OutputEncoding = System.Text.Encoding.UTF8;
//Declaração de variáveis locais
float moeda, conversorReal, resultado;
int escolha;
Console.WriteLine("Conversor de Moedas 🪙💲");
Console.WriteLine("Digite o Valor em Reais que você quer converter: ");
float.TryParse(Console.ReadLine()!, out moeda);
Console.WriteLine("\nDigite 1 para converter para dólar\nDigite 2 para converter para libras\nDigite: ");
int.TryParse(Console.ReadLine()!, out escolha);
switch (escolha)
{
    case 1:
        Console.WriteLine(" Digite o valolr do dólar turismo: ");
        float.TryParse(Console.ReadLine()!.Replace(".", ","), out conversorReal);
        resultado = moeda * conversorReal;
        Console.WriteLine($"R${moeda} x U${conversorReal} = R${resultado}");
        break;

    case 2:
        Console.WriteLine("Digite o valor do real: ");
        float.TryParse(Console.ReadLine()!.Replace(".", ","), out conversorReal);
        resultado = moeda * conversorReal;
        Console.WriteLine($"R${moeda} x U${conversorReal} = U${resultado}");
        break;

    default:
        Console.WriteLine("Digite um valor válido");
        break;


}

