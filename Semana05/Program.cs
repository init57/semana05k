using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;


namespace Semana05
{
    public class Program
    {
        internal static int prioridad(char op)
        {
            switch (op)
            {
                case '+':
                case '-':return 1;
                case '*':
                case '/':return 2;
                case '^':return 3;
            }
            return -1;
        }
        public static string infijo_a_postfijo(string cadena_infijo)
        {
            string print_postfijo = "";
            Stack<char> pila = new Stack<char>();
            for (int i = 0; i < cadena_infijo.Length; i++)
            {
                char c = cadena_infijo[i];
                if (char.IsLetterOrDigit(c))
                {
                    print_postfijo += c;
                }
                else if (c == '(')
                {
                    pila.Push(c);
                }
                else if (c == ')')
                {
                    while (pila.Count > 0 && pila.Peek() != '(')
                    {
                        print_postfijo += pila.Pop();
                    }
                    if (pila.Count > 0 && pila.Peek() != '(')
                    {
                        return "expresion invalida";
                    }
                    else
                    {
                        pila.Pop();
                    }
                }
                else
                {
                    while (pila.Count > 0 && prioridad(c) <= prioridad(pila.Peek()))
                    {
                        print_postfijo += pila.Pop();
                    }
                    pila.Push(c);
                }
            }
            while (pila.Count > 0)
            {
                print_postfijo += pila.Pop();
            }
            return print_postfijo;
        }
        static void Main(string[] args)
        {
            string exp = "a*(b-c(d*e(f/g)-h)+i)*j-k";
            Console.WriteLine(infijo_a_postfijo(exp));
        }       
    }
}
