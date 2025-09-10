namespace classListas;

public class Funciones
{
    //Las funciones contienen logica de negocio, una funcion no debe de tener mas de 15 lineas
    //Que es un metodo: es un codigo pequeño que se ejecuta al llamarlo
    public static void examples()
    {
     int suma = sumar(5,5);
     Console.WriteLine($"La suma de esos nros es: {suma}");
     int multiplicacion = multiplicar(5, 5);
     Console.WriteLine($"La multiplicacion entre {5} y {5}: {multiplicacion}");
    }

    public static int sumar(int a , int b)
    {
        return a + b;
    }

    public static int multiplicar(int a, int b)
    {
        return a * b;
    }
}