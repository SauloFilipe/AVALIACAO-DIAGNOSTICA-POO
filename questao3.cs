//questao3 maior digito entre 10

using System;

class Program
{
    static void Main()
    {
        int[] numeros = new int[10];
        Console.Write("Digite 10 numeros de sua preferuncia!");

        for (int i = 0; i < 10; i++){
            Console.WriteLine("Digite um numero: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }

        int maior = numeros[0];

        for(int i = 1; i <10; i++){
            if(numeros[i] > maior){
                maior = numeros[i];
            }
        }

        Console.WriteLine("Maior numero digitado: " + maior);
    }
}