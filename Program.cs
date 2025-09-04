using System.Diagnostics;
using System.Reflection;
using Newtonsoft.Json;

class F
{
    public int i1 { get; set; }
    public int i2 { get; set; }
    public int i3 { get; set; }
    public int i4 { get; set; }
    public int i5 { get; set; }

    public static F Get() => new F { i1 = 1, i2 = 2, i3 = 3, i4 = 4, i5 = 5 };
}

class CsvSerializer
{
    // Сериализация в CSV через Reflection
    public static string Serialize<T>(T obj)
    {
        var type = typeof(T);
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var values = props.Select(p => p.GetValue(obj)?.ToString() ?? "");
        return string.Join(";", values);
    }

    // Десериализация из CSV в объект
    public static T Deserialize<T>(string csv) where T : new()
    {
        var type = typeof(T);
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var values = csv.Split(';');

        var obj = new T();
        for (int i = 0; i < props.Length; i++)
        {
            var propType = props[i].PropertyType;
            object converted = Convert.ChangeType(values[i], propType);
            props[i].SetValue(obj, converted);
        }

        return obj;
    }
}

class Program
{
    static void Main()
    {
        const int iter = 100000; 
        var f = F.Get();
        string result = "";

        // сериализация
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < iter; i++)
            result = CsvSerializer.Serialize(f);
        sw.Stop();
        Console.WriteLine($"CSV: Время сериализации ({iter} итераций) = {sw.ElapsedMilliseconds} мс");

        // десериализация
        sw.Restart();
        for (int i = 0; i < iter; i++)
            CsvSerializer.Deserialize<F>(result);
        sw.Stop();
        Console.WriteLine($"CSV: Время десериализации ({iter} итераций) = {sw.ElapsedMilliseconds} мс");


        // Newtonsoft.Json
        sw.Restart();
        for (int i = 0; i < iter; i++)
            result = JsonConvert.SerializeObject(f);
        sw.Stop();
        Console.WriteLine($"NewtonsoftJson: Время сериализации ({iter} итераций) = {sw.ElapsedMilliseconds} мс");

        sw.Restart();
        for (int i = 0; i < iter; i++)
            JsonConvert.DeserializeObject<F>(result);
        sw.Stop();
        Console.WriteLine($"NewtonsoftJson: Время десериализации ({iter} итераций) = {sw.ElapsedMilliseconds} мс");


        // время вывода в консоль
        sw.Restart();
        Console.WriteLine(result);
        sw.Stop();
        Console.WriteLine($"Время вывода в консоль = {sw.ElapsedMilliseconds} мс");
    }
}
