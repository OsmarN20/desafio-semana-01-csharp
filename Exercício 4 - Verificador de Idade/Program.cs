int idade = 18;

bool verificar = idade >= 18;
bool verificar2 = idade < 18;

string resultado = verificar ? "Maior de idade" : "Menor de idade";
string resultado2 = verificar2 ? "Maior de idade" : "Menor de idade";

Console.WriteLine("===== Verificador de Idade =====\n");
Console.WriteLine($"18 Anos: {resultado}");
Console.WriteLine($"15 Anos: {resultado2}");
Console.WriteLine("\n================================");
