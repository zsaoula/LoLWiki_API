// See https://aka.ms/new-console-template for more information
using Model;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text.Json;

using var client = new HttpClient();
client.BaseAddress = new Uri("https://localhost:7045/");
client.DefaultRequestHeaders.Accept.Clear();
client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

HttpResponseMessage response = await client.GetAsync("/Champion");

if (response.IsSuccessStatusCode)
{
    var responseBody = await response.Content.ReadAsStringAsync();
    try
    {
        var champions = JsonConvert.DeserializeObject<List<Champion>>(responseBody);
        //var champions = JsonSerializer.Deserialize<List<Champion>>(responseBody);
        if (champions != null)
        {
            foreach (var champion in champions)
            {
                Console.WriteLine($" Nom : {champion.Name}, Bio : {champion.Bio}");
            }
        }
        Console.ReadLine();
    }
    catch (Exception)
    {
        Console.WriteLine("Something went wrong.");
    }
}


