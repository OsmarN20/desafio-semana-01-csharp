int CalcularMedia()
{
    int nota1 = 7;
    int nota2 = 5;
    int nota3 = 9;

    int somavalores = nota1 + nota2 + nota3;
    int resultado = somavalores / 3;
    return resultado;
}

var resultado = CalcularMedia();
Console.WriteLine("======= Calcudor de Média =======\n");
Console.WriteLine($"Primeira Nota: 7");
Console.WriteLine($"Segunda Nota: 5");
Console.WriteLine($"Terceira Nota: 9\n");
Console.WriteLine($"Á média é: {resultado}");
Console.WriteLine("\n=================================");