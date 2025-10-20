using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilaPalabraInvertida
{
    public class CadenaInversor
    {
        public string Invertir(string palabra)
        {
            Stack<char> pila = new Stack<char>();

            // Apilar todos los caracteres (incluyendo espacios)
            foreach (char c in palabra)
            {
                pila.Push(c);
            }

            //construir la cadena invertida
            string invertida = "";
            while (pila.Count > 0)
            {
                invertida += pila.Pop();
            }

            return invertida;
        }
    }
}
