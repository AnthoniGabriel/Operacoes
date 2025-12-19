using System.Text.RegularExpressions;

namespace Operacoes;

class Program
{
    static void Main()
    {
        Console.WriteLine("Insira dois números para que eles sejam somados, subtraídos, multiplicados, divididos e seja dada a média entre eles. Insira o primeiro número e logo após o segundo.");

        Console.Write("\nPrimeiro número: ");
        string numero1txt = Console.ReadLine();

        Console.Write("Segundo número: ");
        string numero2txt = Console.ReadLine();
        
        bool passou = false;
        bool erro1 = false;
        bool erro2 = false;
        


        if ((Regex.IsMatch(numero1txt, "[a-zA-Z]") || Regex.IsMatch(numero2txt, "[a-zA-Z]")))
        {
            Console.WriteLine("\nErro! Somente números!");
            erro1 = true;
        }

        if (string.IsNullOrWhiteSpace(numero1txt) || string.IsNullOrWhiteSpace(numero2txt))
        {
            Console.WriteLine("\nERRO! Você não preencheu um ou nenhum campo!");
            erro2 = true;
            
        }
        else if ((double.TryParse(numero1txt, out double numero1) && double.TryParse(numero2txt, out double numero2)))
        {
            passou = true;


            double soma = numero1 + numero2;
            double subtracao = numero1 - numero2;
            double multiplicacao = numero1 * numero2;
            double media = (numero1 + numero2) / 2;



            Console.WriteLine("\nResultados: ");
            Console.WriteLine($"Soma: {soma}");
            Console.WriteLine($"Subtração: {subtracao}");
            Console.WriteLine($"Multiplicação: {multiplicacao}");

            if (numero2 != 0)
            {
                Console.WriteLine($"Divisão: {numero1 / numero2}");
            }
            else
            {
                Console.WriteLine("Divisão: ERRO! Não é possível dividir por zero!");
            }
            Console.WriteLine($"Média: {media}");
        }
        
        if (!passou && ((!erro1 && !erro2)) || string.IsNullOrWhiteSpace(numero1txt) && !string.IsNullOrWhiteSpace(numero2txt) || string.IsNullOrWhiteSpace(numero2txt) && !string.IsNullOrWhiteSpace(numero1txt) || erro1 && !erro2)
        {
            Console.WriteLine("\nERRO! Entrada inválida.");
        }

    }
}