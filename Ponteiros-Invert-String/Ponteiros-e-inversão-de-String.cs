using System;
class ReverseString {
    public static string reverseString(string s) { //Função. É o void do C#.

        char[] caracteres = s.ToCharArray(); /*Converte a string em um array de caracteres, para que seja possível inverter a 
                                             ordem dos caracteres. Os colchetes no char representam o array de caracteres.*/

        Array.Reverse(caracteres); //Inverte a ordem dos caracteres do array.
        return new string(caracteres); //Retorna a string invertida para a string resultado no Main().
    }
}
class Program
{
    static void Main() //int main() do C#
    {
        string resultado = ReverseString.reverseString("Abc123"); /*.Define uma string e chama a função para inverter a string 
                                                                  definida dentro do parenteses.*/

        Console.WriteLine(resultado); //Exibe o resultado da função na tela.
    }
}