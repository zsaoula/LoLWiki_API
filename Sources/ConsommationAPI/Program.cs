// See https://aka.ms/new-console-template for more information
using Model;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using WebAPI.DTO;

using (var client = new HttpClient())
{
    client.BaseAddress = new Uri("https://localhost:7045/");
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    HttpResponseMessage response = await client.GetAsync("/Champion");

    if (response.IsSuccessStatusCode)
    {
        var responseBody = await response.Content.ReadAsStringAsync();
        try
        {
            var champions = JsonConvert.DeserializeObject<List<ChampionDTO>>(responseBody);
            //var champions = JsonSerializer.Deserialize<List<Champion>>(responseBody);
            if (champions != null)
            {
                foreach (var champion in champions)
                {
                    Console.WriteLine($" Nom : {champion.Name}, Bio : {champion.Bio}, Icon : {champion.Icon}, Image : {champion.Image}, Classe : {champion.Class}\n");

                    Console.WriteLine($" Characteristics : {champion.Characteristics?.ToString()}, Skins : {champion.Skins?.ToString()}, Skills : {champion.Skills?.ToString()}");
                }
            }
            Console.ReadLine();
        }
        catch (Exception)
        {
            Console.WriteLine("Something went wrong.");
        }
    }

}




