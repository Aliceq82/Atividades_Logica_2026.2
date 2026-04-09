using System;

class Program
{
    static void Main()
    {
        // Dados do Herói
        Console.WriteLine("=== As aventuras do Herói contra o Dragão Vermelho ===\n");

        Console.Write("Nome do Herói: ");
        string nome = Console.ReadLine();

        Console.Write("Classe do Herói (Mago, Clérigo, Guerreiro, Druida, Anão, Elfo, Troll): ");
        string classe = Console.ReadLine();

        Console.Write("Nível do Herói: ");
        int nivel = int.Parse(Console.ReadLine());

        Console.Write("Pontos de Vida (HP): ");
        double hp = double.Parse(Console.ReadLine());

        Console.Write("Pontos de Magia (Mana): ");
        int mana = int.Parse(Console.ReadLine());

        Console.Write("Ouro na mochila: ");
        double ouro = double.Parse(Console.ReadLine());

        Console.WriteLine("\n=== RESULTADO DA AVENTURA ===\n");

        // 1. REGRAS IMPORTANTES
        if (classe == "Troll")
        {
            Console.WriteLine($"{nome} é um Troll! Expulso imediatamente da guilda!");
            return;
        }
        else if (classe != "Troll" && !(nivel < 5))
        {
            Console.WriteLine($"{nome} pode entrar na guilda. (Classe diferente de Troll e nível >= 5)");
        }
        else
        {
            Console.WriteLine($"{nome} NÃO pode entrar na guilda. (Nível muito baixo)");
            return;
        }

        // 2. CÁLCULO DO PODER
        double poderBase = (nivel * 10) + (hp / 2) - 5;
        Console.WriteLine($"Poder Base calculado: {poderBase}");

        // 3. REGRA DO DANO CRÍTICO DO HERÓI
        if (poderBase % 2 == 0)
        {
            Console.WriteLine(" ATAQUE CRÍTICO ATIVADO! (Poder Base é par)");
        }

        // Variável PARA ANALISAR SE O HERÓI PODE ATACAR OU NÃO
        bool podeAtacar = false;

        // 4. REGRA DA MAGIA (para classes mágicas de outras espécies)
        if (classe == "Mago" || classe == "Druida" || classe == "Clérigo")
        {
            if (mana >= 30 && nivel <= 100)
            {
                Console.WriteLine($"{classe} pode atacar com magia! (Mana: {mana}, Nível: {nivel})");
                podeAtacar = true;
            }
            else
            {
                Console.WriteLine($"O cajado falha! {classe} não tem mana suficiente ou nível muito alto.");
            }
        }
        // 5. REGRA DO ATAQUE FÍSICO
        else if (classe == "Guerreiro" || classe == "Anão" || classe == "Elfo")
        {
            if (hp > 20 && poderBase > 50)
            {
                Console.WriteLine($"{classe} pode atacar fisicamente! (HP: {hp}, Poder Base: {poderBase})");
                podeAtacar = true;
            }
            else
            {
                Console.WriteLine($"{classe} não tem força suficiente para atacar.");
            }
        }
        else
        {
            Console.WriteLine("Classe não reconhecida para ataque.");
        }

        // 6. SUBORNO AO DRAGÃO
        if (!podeAtacar)
        {
            Console.WriteLine("\n--- Tentativa de Suborno ---");
            if (ouro > 1000 || classe == "Anão")
            {
                Console.WriteLine($"O dragão aceitou o suborno! {nome} está salvo!");
                if (classe == "Anão")
                {
                    Console.WriteLine("(Anões são ótimos negociantes!)");
                }
                if (ouro > 1000)
                {
                    Console.WriteLine($"(Ouro suficiente: {ouro} moedas)");
                }
            }
            else
            {
                Console.WriteLine($"O dragão recusou o suborno! {nome} virou churrasco! ");
            }
        }
        else
        {
            Console.WriteLine($"\n{nome} está pronto para enfrentar o Dragão! Boa sorte! ");
        }

        Console.WriteLine("\n=== FINAL DA AVENTURA ===");
    }
}