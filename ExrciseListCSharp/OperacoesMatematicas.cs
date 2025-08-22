namespace ExerciseListCSharp;

public static class OperacoesMatematicas
{
    public static void Soma(double val1, double val2) => Console.Write($"A soma de {val1} + {val2} é {val1 + val2} \n");

    public static void Subtracao(double val1, double val2) => Console.Write($"A subtracao de {val1} - {val2} é {val1 - val2} \n");

    public static void Multiplicacao(double val1, double val2) => Console.Write($"A multiplicacao de {val1} * {val2} é {val1 * val2}  \n");

    public static void Divisao(double val1, double val2)
    {
        if (val2 == 0)
        {
            Console.WriteLine("Não é possível realizar divisões por zero \n");
        }

        Console.Write($"A divisao de {val1} / {val2} é {val1 / val2}  \n");
    }
}
