//Exercicio 1: Mensagem de boas vindas personalizada com o nome digitado pelo usuário.

using System.Numerics;
using System.Security.Cryptography;

string nome,  sobrenome;

Console.WriteLine("-=-=- Exercicio 1 -=-=-");
Console.Write("Digite seu nome: ");
nome = Console.ReadLine();

Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo!");
Console.WriteLine("");

//Exercicio 2: Concatene um nome e um sobrenome inseridos pelo usuário e ao final exiba o nome completo.
Console.WriteLine("-=-=- Exercicio 2 -=-=-");
Console.WriteLine("Digite seu nome: ");
nome = Console.ReadLine();
Console.WriteLine("");

Console.WriteLine("Digite seu sobrenome: ");
sobrenome = Console.ReadLine();
Console.WriteLine("");

Console.WriteLine($"Seu nome completo é: {nome} {sobrenome}");
Console.WriteLine("");

//Exercicio 3: Soma, subtração, multiplicação e divisão de dois números pelo usuário.
Console.WriteLine("-=-=- Exercicio 3 -=-=-");
double numero1, numero2;

Console.WriteLine("Digite o primeiro número: ");
numero1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("");

Console.WriteLine("Digite o segundo número: ");
numero2 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("");

Console.WriteLine($"Soma: {numero1} + {numero2} = {numero1 + numero2}");
Console.WriteLine($"Subtração: {numero1} - {numero2} = {numero1 - numero2}");
Console.WriteLine($"Multiplicação: {numero1} * {numero2} = {numero1 * numero2}");
Console.WriteLine($"Divisão: {numero1}/ {numero2} = {numero1 / numero2}");
Console.WriteLine($"Média: ({numero1} + {numero2}) / 2 = {(numero1 + numero2) / 2}");

//Exercicio 4: Conta a quantidade de caracteres que a palavra inserida tem.

string palavra;
Console.WriteLine("-=-=- Exercicio 4 -=-=-");
Console.WriteLine("Digite uma palavra: ");
palavra = Console.ReadLine();

Console.WriteLine($"A palavra {palavra} tem {palavra.Length} caracteres.");

//Exercicio 5: Crie um programa que verifica se a placa é válida, seguindo as regras:
//- A placa deve ter 7 caracteres alfanuméricos;
//- Os três primeiros caracteres são letras (maiúsculas ou minúsculas);
//- Os quatro últimos caracteres são números;

string placaVeiculo;
Console.WriteLine("-=-=- Exercicio 5 -=-=-");
Console.WriteLine("Digite a placa do veículo (formato ABC-1234): ");

placaVeiculo = Console.ReadLine();

bool letras = placaVeiculo.Substring(0, 3).All(char.IsLetter);
bool numeros = placaVeiculo.Substring(placaVeiculo.Length - 4, 4).All(char.IsNumber);

if (placaVeiculo.Length == 7)
{
    if (letras && numeros)
    {
        Console.WriteLine("Placa válida!");
    }
    else
    {
        Console.WriteLine("Placa inválida! O formato correto é ABC-1234.");
    }
}
else
{
    Console.WriteLine("Placa inválida! A placa deve conter 7 caracteres.");
    return;
}

//Exercicio 6: Crie um programa que exibe a datual em diversos formatos, seguindo as regras:
//- Formato completo(dia da semana, dia do mês, mês, ano, hora, minutos, segundos).
//- Apenas a data no formato "01/03/2024".
//- Apenas a hora no formato de 24 horas.
//- A data com o mês por extenso.

Console.WriteLine("-=-=- Exercicio 6 -=-=-");
DateTime dataAtual = DateTime.Now;
DayOfWeek diaSemana = dataAtual.DayOfWeek;

Console.WriteLine($"Formato completo: Dia da semana: {diaSemana}, Dia do mês:{dataAtual.ToString("dd")};");
Console.Write($", Mês: {dataAtual.ToString("MMMM")}, Ano: {dataAtual.ToString("yyyy")}, Hora: {dataAtual.ToString("H")}");
Console.Write($", Minutos: {dataAtual.ToString("mm")}, Segundos: {dataAtual.ToString("ss")}");