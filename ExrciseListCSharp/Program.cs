using System.Globalization;
using System.Text.RegularExpressions;

namespace ExerciseListCSharp;

class Program
{
    static void Main()
    {
        ex01();
        ex02();
        ex03();
        ex04();
        ex05();
        ex06();
    }

    public static void ex01()
    {
        Console.WriteLine("Exercício 01");
        Console.WriteLine("Por favor, informe o seu nome: ");
        var nome = Console.ReadLine();
        Console.WriteLine($"Olá {nome}! Seja muito bem-vindo!");
    }

    public static void ex02()
    {
        Console.WriteLine("Informe o seu primeiro nome:");
        var nome = Console.ReadLine();
        Console.WriteLine("Informe o seu sobrenome:");
        var sobrenome = Console.ReadLine();

        Console.WriteLine($"Nome completo: {nome} {sobrenome}");
    }

    public static void ex03()
    {
        Console.WriteLine("Informe o primeiro valor:");
        var input1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Informe o primeiro valor:");
        var input2 = Convert.ToDouble(Console.ReadLine());
        OperacoesMatematicas.Soma(val1: input1, val2: input2);
        OperacoesMatematicas.Subtracao(val1: input1, val2: input2);
        OperacoesMatematicas.Multiplicacao(val1: input1, val2: input2);
        OperacoesMatematicas.Divisao(val1: input1, val2: input2);
    }

    public static void ex04()
    {
        Console.WriteLine("Digite uma ou mais palavras: ");
        var text = Console.ReadLine() ?? "";

        // Utilizando loop
        int count = 0;
        foreach (var letra in text)
        {
            if (letra != ' ') count++;
        }
        Console.WriteLine("Total de palavras: " + count);

        // Manipulando textos
        var cleanText = text.Replace(" ", "");
        Console.WriteLine("Total de palavras: " + cleanText.Count());
    }

    public static void ex05()
    {
        Console.WriteLine("Informe a placa do veículo:");
        var entrada = Console.ReadLine() ?? string.Empty;
        var placa = Regex.Replace(entrada.Trim(), "[^A-Za-z0-9]", "").ToUpperInvariant();

        if (string.IsNullOrEmpty(placa)) 
            Console.WriteLine("A placa não foi informada");

        if (placa.Length != 7)
            Console.WriteLine("A placa deve conter 7 caracteres (3 letras + 4 números)");

        for (int i = 0; i < 3; i++)
            if (!char.IsLetter(placa[i]))
                Console.WriteLine("Os 3 primeiros caracteres devem ser letras de (A-Z)");

        for (int i = 3; i < 7; i++)
            if (!char.IsDigit(placa[i]))
                Console.WriteLine("Os 4 últimos caracteres devem ser número de (0-9)");

        if (!Regex.IsMatch(placa, "^[A-Z]{3}[0-9]{4}$"))
            Console.WriteLine("formato inválido (esperado LLLDDDD).");

        Console.WriteLine("Placa válida");
    }       

    public static void ex06()
    {
        Console.WriteLine("Escolha o formato de exibição da data:");
        Console.WriteLine("1 - Formato completo (dia da semana, dia do mês, mês, ano, hora, minutos, segundos)");
        Console.WriteLine("2 - Apenas a data (dd/MM/yyyy)");
        Console.WriteLine("3 - Data com o mês por extenso");
        Console.Write("Opção: ");

        var opcao = Console.ReadLine();
        DateTime agora = DateTime.Now;
        CultureInfo cultura = new CultureInfo("pt-BR"); // garante mês/dia em português

        switch (opcao)
        {
            case "1":
                // Exemplo: sexta-feira, 22 de agosto de 2025 14:35:42
                Console.WriteLine(agora.ToString("F", cultura));
                break;

            case "2":
                // Exemplo: 22/08/2025
                Console.WriteLine(agora.ToString("dd/MM/yyyy"));
                break;

            case "3":
                // Exemplo: 22 de agosto de 2025
                Console.WriteLine(agora.ToString("dd 'de' MMMM 'de' yyyy", cultura));
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
}