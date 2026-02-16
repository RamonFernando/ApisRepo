
namespace Apis
{
    public class RequestGetAsync
    {
        public static async Task<SWAPIResponse?> GetCharactersAsync(string url)
        {
            using HttpClient client = new HttpClient();
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.NotFound) return null;
                    if (response.StatusCode == HttpStatusCode.BadRequest) return null;
                    Console.WriteLine("Error al obtener los datos de la API. Estado: " + response.StatusCode);
                    return null;
                }
                string responseJson = await response.Content.ReadAsStringAsync();
                SWAPIResponse? apiResponse = JsonSerializer.Deserialize<SWAPIResponse>(responseJson);
                return apiResponse;
            }
        }

        /// <summary>Obtiene un personaje por ID o URL (GET /people/1/ devuelve un solo objeto)</summary>
        public static async Task<Character?> GetCharacterByIdOrUrlAsync(string urlOrId)
        {
            string url = urlOrId.StartsWith("http") ? urlOrId : $"{BaseUrl.Replace("/people", "")}/people/{urlOrId.Trim()}/";
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.NotFound) return null;
                if (response.StatusCode == HttpStatusCode.BadRequest) return null;
                Console.WriteLine("Error al obtener el personaje. Estado: " + response.StatusCode);
                return null;
            }
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Character>(json);
        }

        /// <summary>Obtiene todos los personajes paginados para filtrar en cliente</summary>
        public static async Task<List<Character>> GetAllPeopleAsync()
        {
            var list = new List<Character>();
            string? nextUrl = BaseUrl + "/";
            while (!string.IsNullOrEmpty(nextUrl))
            {
                var resp = await GetCharactersAsync(nextUrl);
                if (resp?.Results != null) list.AddRange(resp.Results);
                nextUrl = resp?.Next;
            }
            return list;
        }

        /// <summary>Obtiene especies (GET /species/?search=X) - cada especie tiene array "people" con URLs</summary>
        public static async Task<SpeciesResponse?> GetSpeciesAsync(string search)
        {
            string url = $"https://swapi.dev/api/species/?search={Uri.EscapeDataString(search)}";
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SpeciesResponse>(json);
        }

        /// <summary>Obtiene naves (GET /starships/?search=X) - cada nave tiene array "pilots" con URLs de personajes</summary>
        public static async Task<StarshipResponse?> GetStarshipsAsync(string search)
        {
            string url = $"https://swapi.dev/api/starships/?search={Uri.EscapeDataString(search)}";
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<StarshipResponse>(json);
        }
    }

    public class StarshipResponse
    {
        [JsonPropertyName("results")]
        public List<StarshipResult>? Results { get; set; }
    }

    public class StarshipResult
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("pilots")]
        public List<string>? Pilots { get; set; }
    }

    public class SpeciesResponse
    {
        [JsonPropertyName("results")]
        public List<SpeciesResult>? Results { get; set; }
    }

    public class SpeciesResult
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("people")]
        public List<string>? People { get; set; }
    }

    public class SWAPIResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("next")]
        public string? Next { get; set; }

        [JsonPropertyName("previous")]
        public string? Previous { get; set; }

        [JsonPropertyName("results")]
        public List<Character>? Results { get; set; }
    }
}
