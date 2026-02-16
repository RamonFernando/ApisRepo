namespace ApiRickAndMorty
{
    public class RequestGetAsync
    {
        public static async Task<RickMortyResponse?> GetCharactersAsync(string url)
        {
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.NotFound) return null;
                if (response.StatusCode == HttpStatusCode.BadRequest) return null;
                Console.WriteLine("Error al obtener los datos de la API. Estado: " + response.StatusCode);
                return null;
            }
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<RickMortyResponse>(json);
        }

        public static async Task<Character?> GetCharacterByIdAsync(int id)
        {
            string url = $"{BaseUrl}/{id}";
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Character>(json);
        }

        public static async Task<Character?> GetCharacterByUrlAsync(string url)
        {
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Character>(json);
        }

        public static async Task<LocationResponse?> GetLocationsAsync(string urlOrQuery)
        {
            string url = urlOrQuery.StartsWith("http") ? urlOrQuery : $"https://rickandmortyapi.com/api/location/?{urlOrQuery}";
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<LocationResponse>(json);
        }

        public static async Task<EpisodeResponse?> GetEpisodesAsync(string urlOrQuery)
        {
            string url = urlOrQuery.StartsWith("http") ? urlOrQuery : $"https://rickandmortyapi.com/api/episode/?{urlOrQuery}";
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<EpisodeResponse>(json);
        }

        public static async Task<List<Character>> GetAllCharactersPaginatedAsync(string baseQuery)
        {
            var list = new List<Character>();
            string? nextUrl = string.IsNullOrEmpty(baseQuery) ? BaseUrl : $"{BaseUrl}?{baseQuery}";
            while (!string.IsNullOrEmpty(nextUrl))
            {
                var resp = await GetCharactersAsync(nextUrl);
                if (resp?.Results != null) list.AddRange(resp.Results);
                nextUrl = resp?.Info?.Next;
            }
            return list;
        }
    }

    public class RickMortyResponse
    {
        [JsonPropertyName("info")]
        public RickMortyInfo? Info { get; set; }
        [JsonPropertyName("results")]
        public List<Character>? Results { get; set; }
    }

    public class RickMortyInfo
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }
        [JsonPropertyName("pages")]
        public int Pages { get; set; }
        [JsonPropertyName("next")]
        public string? Next { get; set; }
        [JsonPropertyName("prev")]
        public string? Prev { get; set; }
    }

    public class LocationResponse
    {
        [JsonPropertyName("info")]
        public RickMortyInfo? Info { get; set; }
        [JsonPropertyName("results")]
        public List<LocationResult>? Results { get; set; }
    }

    public class LocationResult
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("residents")]
        public List<string>? Residents { get; set; }
    }

    public class EpisodeResponse
    {
        [JsonPropertyName("info")]
        public RickMortyInfo? Info { get; set; }
        [JsonPropertyName("results")]
        public List<EpisodeResult>? Results { get; set; }
    }

    public class EpisodeResult
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("episode")]
        public string? EpisodeCode { get; set; }
        [JsonPropertyName("characters")]
        public List<string>? Characters { get; set; }
    }
}
