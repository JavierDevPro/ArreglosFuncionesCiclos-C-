namespace classListas;

public class Ciclos
{
    public static void ciclos()
    {
        // en este caso el ciclo for tiene
        // una Inicializacion de un valor i como 0
        // una Condicion que se tiene que cumplir para concretar en ciclo
        // un Incremento o decremento dependiendo de lo que se busca para llegar a la codicion.
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(i);
        }
        
        //recorrer notas
        int[] notas = { 10, 20, 30, 40, 50 };
        for (int i = 0; i < notas.Length; i++)
        {
            Console.WriteLine($"las notas son: {notas[i]}");
        }
        
        contarEnDosPositivo(20);
        contarEnDosNegativo(60, 0);
        contarSpanPersonalizado(0, 50, 3);
        
        //Ciclo while
        int contadorA = 0;
        while (contadorA < 3)
        {
            Console.WriteLine($"las contas son: {contadorA}");
            contadorA++;
        }
        Console.WriteLine($"Contador final termino como: {contadorA}");

        // Ejercicio
        int numeroIngre;
        int sumador = 0;
        int contador = 0;
        Console.WriteLine($"Ingrese un numero: (0) - para terminar");
        numeroIngre = int.Parse(Console.ReadLine());
        while (numeroIngre != 0)
        {
            Console.WriteLine($"Ingrese un numero: (0) - para terminar");
            numeroIngre = int.Parse(Console.ReadLine());
            sumador += numeroIngre;
            contador++;
        }
        Console.WriteLine($"Sumador final termino como: {sumador}");
        Console.WriteLine($"Contador final de numero termino como: {contador}");

        string stoperNameF = "emilcen";
        string stoperNameM = "roberto";
        List<string> femaleNames = new List<string>();
        List<string> maleNames = new List<string>();

        string temporalName;
        while (true)
        {
            Console.WriteLine("Ingrese un nombre masculino: ");
            temporalName = Console.ReadLine().ToLower();
            if (detectorNombre(stoperNameM, temporalName))
            {
                Console.WriteLine($"Debes plata paga porfavor mr.{temporalName}");
                break;
            }
            maleNames.Add(temporalName);
        }
        while (true)
        {
            Console.WriteLine("Ingrese un nombre femenino: ");
            temporalName = Console.ReadLine().ToLower();
            if (detectorNombre(stoperNameF, temporalName))
            {
                Console.WriteLine($"Debes plata paga porfavor ms.{temporalName}");
                break;
            }
            femaleNames.Add(temporalName);
        }
        Console.WriteLine($"Cantidad de nombres masculinos agregados antes de llegar a {stoperNameM}: {maleNames.Count()}");
        Console.WriteLine($"Cantidad de nombres femeninos agregados antes de llegar a {stoperNameF}: {femaleNames.Count()}");
        Console.WriteLine($"Cantidad total de nombres agregados antes de sus limites: {femaleNames.Count() + maleNames.Count()}");
    }

    public static bool detectorNombre(string name, string temporalName)
    {
        if (temporalName == name)
        {
            return true;
        }
        return false;
    }

    public static void contarEnDosPositivo(int condicion)
    {
        for (int i = 0; i <= condicion; i += 2)
        {
            Console.WriteLine(i);
        }
    }
    
    public static void contarEnDosNegativo(int inicio, int condicion)
    {
        for (int i = inicio; i >= condicion; i -= 2)
        {
            Console.WriteLine($"Decreciendo desde {inicio} hasta {condicion}: {i}");
        }
    }

    public static void contarSpanPersonalizado(int inicio, int condicion, int incremental)
    {
        for (int i = inicio; i <= condicion; i += incremental)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine("span :"+ i+ " par");
            }
            else
            {
                Console.WriteLine("negativo :"+ i +" inpar");
            }
        }
    }
}