using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static readonly HttpClient client = new HttpClient();
    static string API = "http://127.0.0.1:5000/api/v1";
    static string token = "";

    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("\n1.Register  2.Login  3.Products  0.Exit");
            Console.Write("Tanlang: ");
            var cmd = Console.ReadLine();

            if (cmd == "1") await Register();
            else if (cmd == "2") await Login();
            else if (cmd == "3") await Products();
            else break;
        }
    }

    static async Task Register()
    {
        Console.Write("Username: ");
        var u = Console.ReadLine();
        Console.Write("Password: ");
        var p = Console.ReadLine();

        await Post("/auth/register", new { username = u, password = p });
    }

    static async Task Login()
    {
        Console.Write("Username: ");
        var u = Console.ReadLine();
        Console.Write("Password: ");
        var p = Console.ReadLine();

        var res = await Post("/auth/login", new { username = u, password = p });
        if (res != null && res.RootElement.TryGetProperty("access_token", out var t))
        {
            token = t.GetString();
            Console.WriteLine("✅ Login OK");
        }
    }

    static async Task Products()
    {
        if (token == "")
        {
            Console.WriteLine("⛔ Avval login qiling");
            return;
        }

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var r = await client.GetAsync(API + "/products");
        var json = JsonDocument.Parse(await r.Content.ReadAsStringAsync());

        foreach (var p in json.RootElement.GetProperty("items").EnumerateArray())
            Console.WriteLine($"{p.GetProperty("name").GetString()} - ${p.GetProperty("price")}");
    }

    static async Task<JsonDocument> Post(string url, object data)
    {
        var body = new StringContent(
            JsonSerializer.Serialize(data),
            Encoding.UTF8,
            "application/json"
        );

        var r = await client.PostAsync(API + url, body);
        var txt = await r.Content.ReadAsStringAsync();

        Console.WriteLine(r.IsSuccessStatusCode ? "✅ OK" : "❌ Xato");
        return txt.Length > 0 ? JsonDocument.Parse(txt) : null;
    }
}
