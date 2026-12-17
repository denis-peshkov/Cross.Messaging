namespace Cross.Messaging.Discord.Dtos
{
    public class AuthorDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }

        [JsonPropertyName("icon_url")]
        public string Icon { get; set; }
    }
}
