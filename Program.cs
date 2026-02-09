
// Console.Write("Digite o primeiro número: ");
// double número1 = double.Parse(Console.ReadLine());

// Console.Write("Digite o segundo número: ");
// double número2 = double.Parse(Console.ReadLine());

// double soma = número1 + número2;
// double sub  = número1 - número2;
// double mult = número1 * número2;
// double div  = número1 / número2;

// Console.WriteLine("Resultados:");
// Console.WriteLine("Soma: " + soma);
// Console.WriteLine("Subtração: " + sub);
// Console.WriteLine("Multiplicação: " + mult);
// Console.WriteLine("Divisão: " + div.ToString("F2"));


// Console.Write("Digite um número: ");
// double número = double.Parse(Console.ReadLine());

// double dobro = número * 2;
// double triplo = número * 3;

// Console.WriteLine("Resultados:");
// Console.WriteLine("Dobro de" + número +": " + dobro);
// Console.WriteLine("Triplo de" + número +": " + triplo);

// ATIVIDADE 1.3
// Console.Write("Digite teu nome: ");
// string nome = Console.ReadLine();

// Console.WriteLine($"Boa tarde, {nome}!");


// Console.WriteLine("Digite tua idade: ");
// double idade = double.Parse(Console.ReadLine());

// double mais10 = idade + 10;
// Console.WriteLine("Daqui a 10 terás " + mais10 + " anos!");


// Console.Write("Digite um número: ");
// double número = double.Parse(Console.ReadLine());

// if(número % 2 == 0)
// {
//     Console.WriteLine("Esse número é par");
// } else
// {
//     Console.WriteLine("Esse número é ímpar");
// }


// Console.Write("Digite o primeiro número: ");
// double número1 = double.Parse(Console.ReadLine());

// Console.Write("Digite o segundo número: ");
// double número2 = double.Parse(Console.ReadLine());

// if(número1 > número2)
// {
//     Console.WriteLine(número1 + " é maior quanto " + número2);
// } else if(número1 < número2)
// {
//     Console.WriteLine(número1 + " é menor quanto " + número2);
// } else
// {
//     Console.WriteLine("Ambos são iguais");
// }


// ATIVIDADE 2.3
// Console.Write("Digite a nota do estudante: ");
// double nota = double.Parse(Console.ReadLine());

// if(nota > 6)
// {
//     Console.WriteLine("O estudante está aprovado");
// }else if(nota < 6)
// {
//     Console.WriteLine("O estudante está reprovado");
// } else
// {
//     Console.WriteLine("O estudante está em recuperação");
// }


Console.Write("Digite tua idade: ");
double idade = double.Parse(Console.ReadLine());

if(idade < 18 )
{
    Console.WriteLine("Tu és menor de idade");
} else if(idade > 18 && idade <= 59)
{
    Console.WriteLine("Tu és maior de idade");
} else if(idade >= 60)
{
    Console.WriteLine("Tu és idoso");
} else
{
    Console.WriteLine(ERROR!);
}


// ATIVIDADE 2.5
// Console.Write("Digite um número: ");
// double número = double.Parse(Console.ReadLine());

// if(número > 0)
// {
//     Console.WriteLine(número + " é positivo");
// } else if(número < 0)
// {
//     Console.WriteLine(número + " é neagtivo");
// } else
// {
//     Console.WriteLine("Zero não é considerado negativo nem quanto positivo");
// }