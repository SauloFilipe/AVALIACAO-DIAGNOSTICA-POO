//questao1 calculadora com menu de opções

using System;

class HelloWorld {
    static void Main() {
        int opcao = 0;

        while (opcao != 5) {
            Console.WriteLine("=== MENU DA CALCULADORA ===");
            Console.WriteLine("1 - Adicao");
            Console.WriteLine("2 - Subtracao");
            Console.WriteLine("3 - Multiplicacao");
            Console.WriteLine("4 - Divisao");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opcao: ");

            if (!int.TryParse(Console.ReadLine(), out opcao)) {
                Console.WriteLine("Por favor, digite um numero valido.");
                continue;
            }

            if (opcao >= 1 && opcao <= 4) {
                Console.Write("Digite o primeiro numero: ");
                double num1 = Math.Round(double.Parse(Console.ReadLine()), 2);

                Console.Write("Digite o segundo numero: ");
                double num2 = Math.Round(double.Parse(Console.ReadLine()), 2);

                double result = 0;

                switch (opcao) {
                    case 1:
                        result = num1 + num2;
                        Console.WriteLine("Resultado: " + result);
                        break;

                    case 2:
                        result = num1 - num2;
                        Console.WriteLine("Resultado: " + result);
                        break;

                    case 3:
                        result = num1 * num2;
                        Console.WriteLine("Resultado: " + result);
                        break;

                    case 4:
                        if (num2 != 0) {
                            result = num1 / num2;
                            Console.WriteLine("Resultado: " + result);
                        } else {
                            Console.WriteLine("Erro: Nao e possivel dividir por zero.");
                        }
                        break;
                }
            } 
            else if (opcao != 5) {
                Console.WriteLine("Opcao invalida!");
            }
            Console.WriteLine();
        }
        Console.WriteLine("Obrigado por usar a calculadora!");
    }
}