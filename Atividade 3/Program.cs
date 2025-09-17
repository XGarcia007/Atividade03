//Atvidade 03

//desafio 01

try
{
    Console.WriteLine("digite o numerador:");
    int numerador = int.Parse(Console.ReadLine());

    Console.WriteLine("digite o denominador:");
    int denominador = int.Parse(Console.ReadLine());

    int resultado2 = numerador / denominador;
    Console.WriteLine($"O resultado da divisão é: {resultado2}");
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

//Desafio 02

int idade;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade);

char estudante;
Console.WriteLine("você é estudante?: ");
char.TryParse(Console.ReadLine().ToUpper(), out estudante);

if (idade < 12 || estudante == 'S' || idade > 60)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você paga meia.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpa, você paga enteira!.");
}
{

}

//Desafio 03
int idade2;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade2);

char assinatura;
Console.WriteLine("você tem assinatura?: ");
char.TryParse(Console.ReadLine().ToUpper(), out assinatura);

if (idade2 > 16 && assinatura == 'S' || idade2 > 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("você pode jogar.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpa, você não pode jogar!.");
}
{

}


//desafio 04
double nota1, nota2, nota3, resultado;

Console.WriteLine("Qual a primeira nota do seu aluno?");
nota1 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Qual a segunda nota do seu aluno?");
nota2 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Qual a terceira nota do seu aluno?");
nota3 = Convert.ToInt16(Console.ReadLine());

resultado = (nota1 +  nota2 + nota3) / 3;

if (resultado > 7)
{
    Console.WriteLine("Aluno aprovado");
}

if (resultado > 5)
{
    Console.WriteLine("aluno de recuperaçao");

}

else {
    Console.WriteLine("aluno reprovado");
}
