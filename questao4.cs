//questao 4 matriz de alunos e notas

using System;

class Program
{
    static void Main()
    {

        int alunoLimite = 99999;

        string[] estudante = new string[alunoLimite];
        double[] notas = new double[alunoLimite];

        int escolha = 0;
        int contador = 0;

        while (escolha != 4)
        {
            Console.WriteLine("\n=== O que deseja fazer? ===");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Mostrar media das notas");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opcao: ");

            if (!int.TryParse(Console.ReadLine(), out escolha))
            {
                Console.WriteLine("Por favor, digite um número válido.");
                continue;
            }

            switch (escolha)
            {
                case 1:
                    if (contador < alunoLimite)
                    {
                        Console.Write("Nome do aluno: ");
                        estudante[contador] = Console.ReadLine();

                        Console.Write("Nota: ");
                        if (double.TryParse(Console.ReadLine(), out double notaDigitada))
                        {
                            notas[contador] = notaDigitada;
                            contador++;
                            Console.WriteLine("Aluno cadastrado com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Nota inválida! Cadastro cancelado.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Numero maximo de alunos atingido!");
                    }
                    break;

                case 2:
                    Console.WriteLine("\n--- Lista de Estudantes ---");
                    if (contador == 0) Console.WriteLine("Nenhum aluno cadastrado.");
                    
                    for (int i = 0; i < contador; i++)
                    {
                        Console.WriteLine($"{i + 1}. {estudante[i]} - Nota: {notas[i]}");
                    }
                    break;

                case 3:
                    if (contador > 0)
                    {
                        double soma = 0;
                        for (int i = 0; i < contador; i++)
                        {
                            soma += notas[i];
                        }
                        double media = soma / contador;
                        Console.WriteLine($"Media da turma: {media:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Nenhum aluno cadastrado para calcular a media.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Saindo... Até logo!");
                    break;

                default:
                    Console.WriteLine("Opcao invalida!");
                    break;
            }
        }
    }
}