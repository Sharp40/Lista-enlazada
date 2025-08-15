public class ListaEnlazada<T>
{
    public Nodo<T> Cabeza { get; set; }

    public ListaEnlazada()
    {
        Cabeza = new Nodo<T>();
        Cabeza.Siguiente = null!;
    }

    public void Agregar(T dato)
    {
        var nodoActual = Cabeza;

        while (nodoActual.Siguiente is not null)
        {
            nodoActual = nodoActual.Siguiente;
        }

        nodoActual.Siguiente = new Nodo<T>()
        {
            Dato = dato,
            Siguiente = null
        };
    }

    public void Imprimir()
    {
        var nodoActual = Cabeza;

        while (nodoActual.Siguiente is not null)
        {
            nodoActual = nodoActual.Siguiente;
            Console.Write($"({nodoActual.Dato}) -> ");
        }

        Console.WriteLine();
    }


    public T GetDato(T dato)
    {
        var nodoActual = Cabeza;

        while (nodoActual.Siguiente is not null)
        {
            nodoActual = nodoActual.Siguiente;

            if (nodoActual.Dato!.Equals(dato))
            {
                return nodoActual.Dato;
            }
        }

        throw new Exception($"El valor '{dato}' no existe en la lista.");
    }


    public void EliminarNodo(T dato)
    {
        var nodoActual = Cabeza;


        while (nodoActual.Siguiente is not null)
        {
            if (nodoActual.Siguiente.Dato!.Equals(dato))
            {
                nodoActual.Siguiente = nodoActual.Siguiente.Siguiente;
                return;
            }
            nodoActual = nodoActual.Siguiente;
        }

        throw new Exception("El valor que desea eliminar no existe en la lista.");
    }

    public void Vaciar() => Cabeza.Siguiente = null!;

    public bool EstaVacia() => Cabeza.Siguiente is not null;

    public int Contador()
    {
        // Como una lista este empezara por el indice 0 pero como al principio es null es como
        // si fuera -1  :           null -> (4) -> (70) -> (1) -> null
        // El indice seria así:      0      1       2      3
        int contador = 0;

        var nodoActual = Cabeza;

        while (nodoActual.Siguiente is not null)
        {
            nodoActual = nodoActual.Siguiente;
            contador++;
        }

        return contador; // Si no tiene valores
    }

    public int GetIndice()
    {
        // Como una lista este empezara por el indice 0 pero como al principio es null es como
        // si fuera -1  :           null -> (4) -> (70) -> (1) -> null
        // El indice seria así:      -1      0       1      2
        int indice = -1;

        var nodoActual = Cabeza;

        while (nodoActual.Siguiente is not null)
        {
            nodoActual = nodoActual.Siguiente;
            indice++;
        }

        return indice; // Si no tiene valores
    }


    public void AgregarDespuesDe(T dato, T nuevoDato)
    {
        // null -> (2) -> (6) -> (9) -> null
        // Agregamos 3 despues de 6
        // null -> (2) -> (6) -> (3) -> (9) -> null
        // Toma en cuenta que solo sera en el primer valor que encuentre igual en este caso
        // Agregamos 3 despues de 2
        // null -> (2) -> (2) -> null
        // null -> (2) -> (3) -> (2) -> null
        var actual = Cabeza;

        while (actual.Siguiente is not null)
        {
            actual = actual.Siguiente;

            if (actual.Dato!.Equals(dato))
            {
                var nuevoNodo = new Nodo<T>
                {
                    Dato = nuevoDato,
                    Siguiente = actual.Siguiente
                };

                actual.Siguiente = nuevoNodo;
                return;
            }
        }

        throw new Exception("El elemento que donde lo deseas insertar no extiste.");
    }

    public void AgregarAntesDe(T dato, T nuevoDato)
    {
        // null -> (2) -> (6) -> (9) -> null
        // Agregamos 3 antes de 6
        // null -> (2) -> (3) -> (6) -> (9) -> null

        var actual = Cabeza;

        while (actual.Siguiente is not null)
        {
            if (actual.Siguiente.Dato!.Equals(dato))
            {
                var nuevoNodo = new Nodo<T>
                {
                    Dato = nuevoDato,
                    Siguiente = actual.Siguiente
                };

                actual.Siguiente = nuevoNodo;
                return;
            }

            actual = actual.Siguiente;
        }

        throw new Exception($"El valor '{dato}' no existe en la lista.");
    }


    // Este metodo permite que podamos acceder o modificar valores como si fuera un arreglo
    // Ejemplo:                         null -> (1) -> (2) -> null
    // Si lo ves como un array sería:           [   1   |   2   ]
    // Inidices                                     0       1

    public T this[int index]
    {
        get
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "El índice no puede ser negativo.");
            }

            var nodoActual = Cabeza.Siguiente;
            int contador = 0;

            while (nodoActual is not null)
            {
                if (contador == index)
                {
                    return nodoActual.Dato!;
                }

                nodoActual = nodoActual.Siguiente;
                contador++;
            }

            throw new ArgumentOutOfRangeException(nameof(index), "El índice está fuera del rango de la lista.");
        }

        set
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "El índice no puede ser negativo.");
            }

            var nodoActual = Cabeza.Siguiente;
            int contador = 0;

            while (nodoActual is not null)
            {
                if (contador == index)
                {
                    nodoActual.Dato = value;
                    return;
                }

                nodoActual = nodoActual.Siguiente;
                contador++;
            }

            throw new ArgumentOutOfRangeException(nameof(index), "El índice está fuera del rango de la lista.");
        }
    }

}