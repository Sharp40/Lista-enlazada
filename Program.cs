class Program
{
    public static void Main(String[] args)
    {
        ListaEnlazada<string> frutas = new ListaEnlazada<string>();

        frutas.Agregar("Manzana");
        frutas.Agregar("Pera");
        frutas.Agregar("Sandía");
        frutas.Agregar("Naranja");

        // frutas.Imprimir();

        // // Si el valor buscado no se encuentra en la lista caera en una excepción.
        // string valorBuscado = "Pera";
        // Console.WriteLine($"Obtener {valorBuscado} de la lista: {frutas.GetDato(valorBuscado)}");


        // frutas.EliminarNodo(valorBuscado);
        // frutas.Imprimir();
        // Console.WriteLine($"¿Existen elemento? {frutas.EstaVacia()}");
        // Console.WriteLine($"Cuantos elementos tiene? {frutas.Contador()}");

        // frutas.Vaciar();
        // frutas.Imprimir();
        // Console.WriteLine($"¿Existen elemento? {frutas.EstaVacia()}");
        // Console.WriteLine($"Cuantos elementos tiene? {frutas.Contador()}");

        // frutas.Agregar("Manzana");
        // frutas.Agregar("Pera");
        // frutas.Agregar("Sandía");
        // frutas.Agregar("Naranja");

        // frutas.AgregarDespuesDe("Naranja", "Piña");
        // frutas.Imprimir();

        // frutas.AgregarAntesDe("Naranja", "Durazno");
        // frutas.Imprimir();

        Console.WriteLine("Elemento en el indice 1: {0}", frutas[1]);


        // Modificar valor por el indice

        frutas.Imprimir(); // Antes
        Console.WriteLine("Modificar el valor del índice 1  por Uvas:");
        frutas[1] = "Uvas";
        frutas.Imprimir(); // despues
    }
}