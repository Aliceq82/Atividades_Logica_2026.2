Console.OutputEncoding = System.Text.Encoding.UTF8;


int salto, termos, resultado = 0;
Console.Write("Digite o n° de Termos: ");
int.TryParse(Console.ReadLine()!, out termos);
Console.Write("Digite o n° do Salto: ");
int.TryParse(Console.ReadLine()!, out salto);
for (int i = 1; i <= termos; i++)
{
    resultado = resultado + salto;
    Console.WriteLine($"{resultado}➡️");
}