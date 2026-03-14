//questao2 percorrendo array

using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o numero inicial: ");
        int inicio_num = int.Parse(Console.ReadLine());
        
        Console.Write("Digite o numero final: ");
        int fim_num = int.Parse(Console.ReadLine());

        if (inicio_num < fim_num)
        {
            for (int i = inicio_num; i <= fim_num; i++)
            {
                Console.WriteLine(i);
            }
        }
        else
        {
            Console.WriteLine("O numero inicial informado e maior ou igual ao final.");
        }
    }
}