using ApiPolymorphicSerialization.Models;
using System.Net.Http.Json;
using System.Text.Json;

Console.WriteLine("WebApplication2 client starting...");

using var client = new HttpClient();
client.BaseAddress = new Uri("https://localhost:7238/");

try
{
    Console.WriteLine("Calling GET /Animal/Get");
    var animals = await client.GetFromJsonAsync<List<Animal>>("Animal/Get");
    Console.WriteLine(JsonSerializer.Serialize(animals));

    Console.WriteLine("Calling GET /Animal/GetByName/Fido");
    var animal = await client.GetFromJsonAsync<Animal>("Animal/GetByName/Fido");
    Console.WriteLine(JsonSerializer.Serialize(animal));
    Console.ReadLine();
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex}");
}