try
{
    Console.WriteLine("digite o numerador:");
    int numerador = int.Parse(Console.ReadLine());

    Console.WriteLine("digite o denominador:");
    int denominador = int.Parse(Console.ReadLine());

    int resultado = numerador / denominador;
    Console.WriteLine($"O resultado da divisão é: {resultado}");   
}
catch (DivideByZeroException)
{
    Console.WriteLine("Erro: Divisao por 0 Nao é permitida.");

}
catch (FormatException)
{
    Console.WriteLine("Erro: Por favor, digite numeros validos.");
}
Console.ReadKey();  