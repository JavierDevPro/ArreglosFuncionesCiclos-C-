using System.Collections;

namespace classListas;

public class List
{
    public static void examplesList()
    {
        //Lists
        List<string> frutas = new List<string>() {"banano", "peras", "papaya", "mango"};
        frutas.Add("manzana");
        frutas.Remove("banano");
        Console.WriteLine($"que que?: '{frutas}' <---- el tipo?");

        foreach (string fruta in frutas)
        {
            Console.WriteLine(fruta);
        }

        edadesList();
        
        //ArrayList
        ArrayList name = new ArrayList() {"aaaa", 1213};
        name.Add(100);
        name.Add("hola mundo querido");
        name.Add(5.2);
        name.Add(true);

        foreach (var nose in name)
        {
            Console.WriteLine(nose);
        }
    }

    public static void edadesList()
    {
        List<int> edades = new List<int>() {10, 20, 30, 40, 50};

        foreach (int edad in edades)
        {
            Console.WriteLine(edad);
        }
    }
}