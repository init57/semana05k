using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
namespace Semana05._1
{
    public class Program
    {
        internal static int priori(char opc)
        {
            switch (opc)
            {
                case '+':
                case '-': return 1;
                case '*':
                case '/': return 2;
                case '^': return 3;
            }
            return -1;
        }
        public static string infijo_a_prefijo(string cadena_infijo)
        {
            string print_prefijo = "";
            Stack<char> pila = new Stack<char>();
            for (int i = cadena_infijo.Length-1;i>=0 ; i--)
            {
                char d = cadena_infijo[i];
                if (char.IsLetterOrDigit(d))
                {
                    print_prefijo += d;
                }
                else if (d == '(')
                {
                    pila.Push(d);
                }
                else if (d == ')')
                {
                    while (pila.Count > 0 && pila.Peek() != '(')
                    {
                        print_prefijo += pila.Pop();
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
                    while (pila.Count > 0 && priori(d) <= priori(pila.Peek()))
                    {
                        print_prefijo += pila.Pop();
                    }
                    pila.Push(d);
                }
            }
            while (pila.Count > 0)
            {
                print_prefijo += pila.Pop();
            }
            return print_prefijo;
        }
        static void Main(string[] args)
        {
            string exp = "a+b-(c-d*(e/f)+^g)+h";
            Console.WriteLine(infijo_a_prefijo(exp));
        }
    }
}
