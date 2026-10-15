using System;

class SumOfDigits {
    public static int sumOfDigits(int n) {
        int soma = 0;

        while (n > 0) { //Enquanto n for maior que 0, o loop continua.
            soma += n % 10; //Adiciona o último dígito de n à soma. n % 10 retorna o último dígito de n.
            n /= 10; //Remove o último dígito de n.
        }

        return soma; //Retorna a soma dos dígitos.
    }
}

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Digite um número inteiro:");
        int numero = int.Parse(Console.ReadLine() ?? "10"); /*Recebe uma string e int.Parse() converte em int.
                                                              ?? indica que se não tiver valor, será atribuído 10.*/

        int resultado = SumOfDigits.sumOfDigits(numero); //Chama a função para calcular a soma dos dígitos do número fornecido.

        Console.WriteLine($"A soma dos dígitos de {numero} é: {resultado}");/*Exibe o resultado da função na tela.
                                                                              $ faz com que {} seja lido como variáveis*/
    }
}