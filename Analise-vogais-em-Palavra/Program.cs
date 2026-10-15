using System;

class CountVowels {
    public static int countVowels(string s) {
        int contador = 0;
        char[] letras = s.ToCharArray(); /*Converte a string em um array de caracteres, para que seja possível inverter a 
                                           ordem dos caracteres. Os colchetes no char representam o array de caracteres.*/

        foreach (char letra in letras){  /*Percorre cada letra do array.*/

            if ("aeiouAEIOU".Contains(letra)){ //Verifica se é uma vogal. Se for, adiciona 1 ao contador.
                contador++;
            }
        }
        return contador; //Retorna o número de vogais encontradas.
    }
}
class Program
{
    static void Main() //int main() do C#
    {   
        Console.WriteLine("Digite uma palavra: "); //Exibe a mensagem na tela para o usuário digitar uma palavra.

        string palavra = Console.ReadLine() ?? ""; /*Recebe um valor String e armazena em palavra. ?? indica que se 
                                                     não tiver valor, será atribuído uma string vazia.*/

        int resultado = CountVowels.countVowels(palavra); /*.Define uma string e chama a função para contar as vogais 
                                                              definida dentro do parenteses.*/

        Console.WriteLine(resultado); //Exibe o resultado da função na tela.
    }
}
