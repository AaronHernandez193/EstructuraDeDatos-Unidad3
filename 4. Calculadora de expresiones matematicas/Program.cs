using System;

namespace _4.Calculadora_de_expresiones_matematicas
{
    internal class Program
    {
        static int Prioridad(char operador)
        {
            if (operador == '+' || operador == '-')
                return 1;
            else if (operador == '*' || operador == '/')
                return 2;
            else if (operador == '^')
                return 3;
            else
                return 0;
        }

        static bool EsOperador(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/' || c == '^';
        }

        // Paso 1: Convertir expresión infija (ej. "3 + 4 * 2") a postfija ("3 4 2 * +")
        static string InfijaAPostfija(string infija)
        {
            Pila pilaOperadores = new Pila();
            string postfija = "";

            for (int i = 0; i < infija.Length; i++)
            {
                char c = infija[i];

                if (char.IsWhiteSpace(c))
                    continue;

                // Si es dígito o punto decimal, leer el número completo
                if (char.IsDigit(c) || c == '.')
                {
                    while (i < infija.Length && (char.IsDigit(infija[i]) || infija[i] == '.'))
                    {
                        postfija += infija[i];
                        i++;
                    }
                    postfija += " ";
                    i--; // Retroceder una posición porque el for incrementará i
                }
                else if (c == '(')
                {
                    pilaOperadores.Apilar(c);
                }
                else if (c == ')')
                {
                    while (!pilaOperadores.Vacia() && pilaOperadores.Tope() != '(')
                    {
                        postfija += pilaOperadores.Desapilar() + " ";
                    }

                    if (!pilaOperadores.Vacia() && pilaOperadores.Tope() == '(')
                    {
                        pilaOperadores.Desapilar(); // Sacar el '('
                    }
                    else
                    {
                        throw new Exception("Paréntesis desbalanceados en la expresión.");
                    }
                }
                else if (EsOperador(c))
                {
                    // Manejo de asociatividad por la derecha para potencia '^'
                    while (!pilaOperadores.Vacia() &&
                          ((c != '^' && Prioridad(c) <= Prioridad(pilaOperadores.Tope())) ||
                           (c == '^' && Prioridad(c) < Prioridad(pilaOperadores.Tope()))))
                    {
                        postfija += pilaOperadores.Desapilar() + " ";
                    }
                    pilaOperadores.Apilar(c);
                }
                else
                {
                    throw new Exception($"Carácter no válido en la expresión: '{c}'");
                }
            }

            // Vaciar los operadores restantes de la pila
            while (!pilaOperadores.Vacia())
            {
                char op = pilaOperadores.Desapilar();
                if (op == '(')
                    throw new Exception("Paréntesis desbalanceados en la expresión.");

                postfija += op + " ";
            }

            return postfija.Trim();
        }

        // Paso 2: Evaluar la expresión postfija usando PilaDouble
        static double EvaluarPostfija(string postfija)
        {
            PilaDouble pilaValores = new PilaDouble();
            string[] tokens = postfija.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (double.TryParse(token, out double numero))
                {
                    pilaValores.Apilar(numero);
                }
                else if (token.Length == 1 && EsOperador(token[0]))
                {
                    double b = pilaValores.Desapilar();
                    double a = pilaValores.Desapilar();
                    double resultado = 0;

                    switch (token[0])
                    {
                        case '+': resultado = a + b; break;
                        case '-': resultado = a - b; break;
                        case '*': resultado = a * b; break;
                        case '/':
                            if (b == 0)
                                throw new DivideByZeroException("No se puede dividir entre cero.");
                            resultado = a / b;
                            break;
                        case '^': resultado = Math.Pow(a, b); break;
                    }

                    pilaValores.Apilar(resultado);
                }
            }

            return pilaValores.Desapilar();
        }

        static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== CALCULADORA DE EXPRESIONES MATEMÁTICAS ===");
                Console.WriteLine("Operadores soportados: +  -  *  /  ^  ( )");
                Console.WriteLine("1. Evaluar expresión matemática");
                Console.WriteLine("2. Salir");
                Console.Write("\nSelecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nPor favor, ingresa un número válido.");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa la expresión (ej. (10 + 5) * 2 ^ 3): ");
                        string expresion = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(expresion))
                        {
                            Console.WriteLine("\nLa expresión no puede estar vacía.");
                            break;
                        }

                        try
                        {
                            string postfija = InfijaAPostfija(expresion);
                            double resultado = EvaluarPostfija(postfija);

                            Console.WriteLine($"\nNotación Infija   : {expresion}");
                            Console.WriteLine($"Notación Postfija : {postfija}");
                            Console.WriteLine($"Resultado         : {resultado}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError al procesar la expresión: {ex.Message}");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Cerrando calculadora...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 2)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 2);
        }
    }
}