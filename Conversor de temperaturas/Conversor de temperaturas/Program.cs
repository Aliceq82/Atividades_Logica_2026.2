// Ativando suporte a emojis e caracteres especiais
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("═══════════════════════════════════════");
Console.WriteLine("       CONVERSOR DE TEMPERATURAS       ");
Console.WriteLine("═══════════════════════════════════════\n");

Console.WriteLine("Escolha a temperatura que vai digitar:");
Console.WriteLine("Escolha uma opção:");
Console.WriteLine("1 - Celsius para Fahrenheit");
Console.WriteLine("2 - Fahrenheit para Celsius");
Console.WriteLine("3 - Kelvin para Celsius");
Console.WriteLine("4 - Kelvin para Fahrenheit");
Console.Write("\nDigite a opção desejada: ");

if (int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.Write("Digite a temperatura: ");

    if (float.TryParse(Console.ReadLine(), out float valor))
    {
        switch (opcao)
        {
            case 1:
                float f1 = (valor * 9 / 5) + 32;
                Console.WriteLine($"\n🔥 {valor:F2}°C = {f1:F2}°F");
                break;

            case 2:
                float c1 = (valor - 32) * 5 / 9;
                Console.WriteLine($"\n❄️ {valor:F2}°F = {c1:F2}°C");
                break;

            case 3:
                float c2 = valor - 273.15f;
                Console.WriteLine($"\n❄️ {valor:F2}K = {c2:F2}°C");
                break;

            case 4:
                float f2 = (valor - 273.15f) * 9 / 5 + 32;
                Console.WriteLine($"\n🔥 {valor:F2}K = {f2:F2}°F");
                break;

            default:
                Console.WriteLine("❌ Opção inválida!");
                break;
        }
    }
    else
    {
        Console.WriteLine("❌ Erro: Digite apenas números!");
    }
}
else
{
    Console.WriteLine("❌ Opção inválida! Digite um número de 1 a 4.");
}

