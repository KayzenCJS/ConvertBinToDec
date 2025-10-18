namespace BinToDec
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Conversor binario a decimal");
            Console.WriteLine("Ingrese hasta 8 digitos binarios (0 y 1):");

            string input = Console.ReadLine();

            if (ValidarEntrada(input))
            {
                int resultado = ConvertirBinarioADecimal(input);
                Console.WriteLine($"\nBinary: {input} = Decimal: {resultado}");
            }
            else
            {
                Console.WriteLine("Error, solo se permiten 1 y 0, maximo 8 digitos.");
            }
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();

        }

        //Valida si se intriduce binario o no
        static bool ValidarEntrada(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length > 8)
                return false;

            foreach(char c in input)
            {
                if (c != '0' && c != '1')
                    return false;
            }

            return true;
        }

        //Convierte a decimal
        /*
         Matematicamente los numeros binarios se calculan de la siguiente manera

        01010111

        Cada uno de estos se debe elevar al exp 2
         
        entonces

        128 | 64| 32 |16 | 8 |4 | 2 | 1
        0     1   0   1   0   1   1   1

        Luego de eso se suman solo los que estan arriba de los (1).
        1 + 2 + 4 + 16 + 64 = 87 👍

         */
        static int ConvertirBinarioADecimal(string binario)
        {
            int decimalResult = 0;
            int longitud = binario.Length;

            for (int i = 0; i < longitud; i++)
            {
                char digitoChar = binario[i];
                int digito = digitoChar - '0';

                // Función matemática: Potencia de 2
                int exponente = longitud - 1 - i;
                int valorPosicional = (int)Math.Pow(2, exponente);

                decimalResult += digito * valorPosicional;
            }

            return decimalResult;
        }


    }
}
