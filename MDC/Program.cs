using System;

class Gcd {
    public static int gcd(int a, int b) {
        int mdc = 1;
        for(int x=1; x<= Math.Min(a, b); x++){ /*Percorre todos os números de 1 até o menor valor entre a e b.
                                                 Math.Min() determina esse menor valor.*/

            if (a % x == 0 && b % x == 0){ /*Se o resto de {a} e o resto de {b} for igual a 0, significa que x
                                             é um divisor comum de a e b. Logo determina que mdc é igual a x*/
                mdc = x;
            }
        }
        return mdc; //Retorna o maior divisor comum encontrado.
    }
}

public class Program
{
    public static void Main(){ //int main() do C#
        Console.WriteLine("Digite o primeiro número inteiro: ");
        int a = int.Parse(Console.ReadLine() ?? "1"); /*Recebe um valor string e int.Parse() converte em int 
                                                        e armazena em a. ?? indica que se não tiver valor, será atribuído 1.*/

        Console.WriteLine("Digite o segundo número inteiro: ");
        int b = int.Parse(Console.ReadLine() ?? "2"); /*Recebe um valor string e int.Parse() converte em int 
                                                        e armazena em b. ?? indica que se não tiver valor, será atribuído 2.*/

        int resultado = Gcd.gcd(a, b);//Chama a função para calcular o MDC de a e b.

        Console.WriteLine($"O MDC de {a} e {b} é: {resultado}");/*Exibe o resultado da função na tela. 
                                                                  $ faz com que {} seja lido como variáveis*/
    }
}
