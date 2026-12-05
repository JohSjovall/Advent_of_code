using System.Runtime.ExceptionServices;

public class IdValueCounter
{
    private static Dictionary<int, int> idCounter = new Dictionary<int, int>();

    public static void Main(string[] args)
    {
        ReadInputs();
        PrintThreeMosetUsedIds();

        long multiply = 1;
        foreach (var kvp in ThreeMosetUsedIds())
        {
            multiply = multiply * kvp.Key;
        }
        Console.WriteLine($"Multiply of three most used IDs: {multiply}");
    }

    private static void PrintThreeMosetUsedIds()
    {
        foreach (var kvp in ThreeMosetUsedIds())
        {
            Console.WriteLine($"ID: {kvp.Key}, Count: {kvp.Value}");
        }
    }

    private static void ReadInputs()
    {
        string fileName = "values/input.txt";
        string fullPath = Path.Combine(Directory.GetCurrentDirectory(), @fileName);
        try
        {
            StreamReader reader = new StreamReader(fullPath);
            String readetId = reader.ReadLine();
            while (readetId != null)
            {
                int id = ConvertIdValues(readetId.Trim());
                if (id != -1)
                {
                    CountIdValue(id);
                }
                else
                {
                    ExceptionDispatchInfo.Capture(new FormatException($"Invalid ID value: {readetId.Trim()}")).Throw();
                }
                readetId = reader.ReadLine();
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"File not found: {fullPath}");
        }
        catch (IOException e)
        {
            Console.WriteLine($"An I/O error occurred while reading the file: {e.Message}");
        }
        catch (Exception e)
        {
            Console.WriteLine("Exception: " + e.Message);
        }
    }

    private static void CountIdValue(int id)
    {
        if (idCounter.ContainsKey(id))
        {
            idCounter[id]++;
        }
        else
        {
            idCounter.Add(id, 1);
        }  
    }

    private static int ConvertIdValues(String id)
    {
        try
        {
            int parsedId = int.Parse(id.Trim());
            return parsedId;
        }
        catch (FormatException)
        {
            Console.WriteLine($"Unable to parse '{id}'");
            return -1; // or any other default value indicating failure
        }
    }

    private static void PrintIdValueCountsSorted()
    {
        var sortedCounts = idCounter.OrderBy(kvp => kvp.Key);
        foreach (var kvp in sortedCounts)
        {
            Console.WriteLine($"ID: {kvp.Key}, Count: {kvp.Value}");
        }
    }

    private static Dictionary<int, int> ThreeMosetUsedIds()
    {
        return idCounter.OrderByDescending(kvp => kvp.Value).Take(3).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }
}