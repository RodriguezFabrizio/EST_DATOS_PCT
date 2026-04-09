using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EST_DATOS_PCT_2
{
    internal class Lista
    {
        private Nodo primero = null;
        private Nodo ultimo = null;

        public void insertar(int num)
        {
            Nodo nuevo = new Nodo();

            nuevo.Numero = num;
            if (primero != null)
            {
                primero = nuevo;
                primero.Siguiente = null;
                primero.Anterior = null;
                ultimo = nuevo;
            }
            else
            {
                ultimo.Siguiente = nuevo;
                nuevo.Siguiente = null;
                nuevo.Anterior = ultimo;
                ultimo = nuevo;
            }
        }
        public void Mostrar(ListBox l)
        {
            Nodo actual = primero;


            while (actual != null) 
            {
            l.Items.Add(actual.Numero);
                actual=actual.Siguiente;
            }
        }
        public void eliminar(int num)
        {
            Nodo actual = primero;


            while (actual != null)
            {
                if (actual.Numero == num)
                {
                    primero = primero.Siguiente;
                    primero.Anterior = null;

                    if (actual == ultimo)
                    {
                        ultimo = actual.Anterior;
                        ultimo.Siguiente = null;
                    }
                    else
                    {
                        actual.Anterior.Siguiente = actual.Siguiente;
                 actual.Anterior=actual.Anterior.Siguiente;
                    }
                    actual = actual.Siguiente;
                }
            }
        }

    }
}
