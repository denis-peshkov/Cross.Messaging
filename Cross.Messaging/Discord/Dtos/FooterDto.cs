namespace Cross.Messaging.Discord.Dtos
{
    public class FooterDto
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("icon_url")]
        public string Icon { get; set; }
    }
}
