namespace _4.Calculadora_de_expresiones_matematicas
{
    public class PilaDouble
    {
        private Nodo tope;

        private class Nodo
        {
            public double Dato;
            public Nodo Siguiente;

            public Nodo(double dato)
            {
                Dato = dato;
            }
        }

        public bool Vacia()
        {
            return tope == null;
        }

        public void Apilar(double dato)
        {
            Nodo nuevo = new Nodo(dato);
            nuevo.Siguiente = tope;
            tope = nuevo;
        }

        public double Desapilar()
        {
            if (Vacia())
                return 0;

            double dato = tope.Dato;
            tope = tope.Siguiente;
            return dato;
        }
    }
}