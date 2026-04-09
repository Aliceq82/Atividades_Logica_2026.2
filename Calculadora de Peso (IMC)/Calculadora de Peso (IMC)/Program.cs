Console.WriteLine("====CALCULADORA DE IMC====");
Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();
Console.WriteLine("Digite seu peso (kg): ");
double.TryParse(Console.ReadLine(), out double peso);
Console.WriteLine("Digite sua altura (m): ");
double.TryParse(Console.ReadLine(), out double altura);

double IMC = peso / Math.Pow(altura, 2);

string classificação = IMC switch
{
    < 18.5 => "magra",
    >= 18.5 and < 25 => "Peso normal",
    >= 25 and < 30 => "Acima do peso",
    >= 30 and < 35 => "Obesidade grau 1",
    _ => "Obesidade grau dois ou mais",

};
Console.WriteLine($"Seu IMC é {IMC}. Sua classificação é {classificação}");