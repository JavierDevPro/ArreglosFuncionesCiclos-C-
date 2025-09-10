namespace classListas;

public class Program
{
    static void Main(string[] args)
    {
        //Funciones y metodos
        Funciones.examples();
        Console.WriteLine($"El resultado de una funcion es: {Funciones.sumar(1,2)}");
        
        //Arreglos
        List.examplesList();
        
        Ciclos.ciclos();
    }
}