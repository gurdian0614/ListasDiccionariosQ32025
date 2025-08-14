
try
{
    //List<string> lista = new List<string>();
    List<string> lista = new List<string>() {
    "Matemáticas",
    "Español",
    "Música",
};
    lista.Add("Programación II");
    lista.Insert(4, "Programación III");
    lista.Insert(lista.Count, "Programación III Nocturna"); // Tener cuidado de no agregar una posicion que no existe, al menos agregar la ultima posicion
    lista.Insert(0, "Programación III");
    //lista.Remove("Programación III");
    //lista.RemoveAll(nombre => nombre.Contains("Programación II"));

    Console.WriteLine($"Número de elementos en la lista: {lista.Count}");
    foreach (string item in lista)
    {
        Console.WriteLine(item);
    }

    Console.WriteLine();

    Dictionary<int, string> dic = new Dictionary<int, string>()
    {
        {1, "Juan Perez" },
        {2, "Carlos Perez" },
    };
    dic.Add(8, "Sandra Perez");

    Console.WriteLine($"Cantidad de registros en el diccionario: {dic.Count}");
    foreach (var item in dic)
    {
        Console.WriteLine($"Clave: {item.Key}, Valor: {item.Value}");
    }
    //Console.WriteLine(dic[10]);
    Console.WriteLine(dic.ContainsValue("10"));
    Console.WriteLine(dic.TryGetValue(8, out string? esValido)); //Muestra valor booleano
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}