namespace tablas_de_multiplicar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("tablas de multiplicar");
                Console.WriteLine("1 generar tabla de multiplicar");
                Console.WriteLine("2 salir del sistema");

                string option;

                Console.WriteLine("seleccione opcion");
                option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        // generar tabla

                        int numero;

                        Console.WriteLine("Ingrese un numero entero");
                        numero = Convert.ToInt32(Console.ReadLine());

                        for (int i = 1; i <= 10; i++)
                        {
                            Console.WriteLine(numero + " x " + i + " = " + (numero * i));
                        }

                        break;

                    case "2":
                        Console.WriteLine("Saliendo del programa");
                        salir = true;

                        break;
                }
            }
        }
    }
}