using System;

class Program
{
    static void Main()
    {
        while (true) // Loop infinito intencional
        {
            Console.Write("Digite um número (0 para sair): ");
            int numero = int.Parse(Console.ReadLine());

            if (numero == 0)
                break; // Sai do loop

            if (numero < 0 || numero > 100)
            {
                Console.WriteLine("Número inválido! Use números de 1 a 100.");
                continue; // Volta ao início do loop
            }

            int contador = 1;
            while (contador <= 10)
            {
                Console.WriteLine($"{numero} x {contador} = {numero * contador}");
                contador++;
            }

            Console.WriteLine();
        }

        Console.WriteLine("Programa encerrado!");
    }
}
