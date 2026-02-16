
namespace Apis
{
    public class Character
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("height")]
        public string? Height { get; set; }
        
        [JsonPropertyName("mass")]
        public string? Mass { get; set; }

        [JsonPropertyName("hair_color")]
        public string? HairColor { get; set; }

        [JsonPropertyName("skin_color")]
        public string? SkinColor { get; set; }

        [JsonPropertyName("eye_color")]
        public string? EyeColor { get; set; }

        [JsonPropertyName("birth_year")]
        public string? BirthYear { get; set; }

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("species")]
        public List<string>? Species { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>Extrae el ID del personaje desde la URL (ej: https://swapi.dev/api/people/1/ -> 1)</summary>
        public int? GetIdFromUrl()
        {
            if (string.IsNullOrEmpty(Url)) return null;
            var parts = Url.TrimEnd('/').Split('/');
            return parts.Length > 0 && int.TryParse(parts[^1], out var id) ? id : null;
        }
        
        public static readonly List<Character> MyFavorites = new List<Character>();
    }
    
}
