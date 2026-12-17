namespace Cross.Messaging.Discord.Dtos
{
    public class DiscordMessageDto
    {
        [JsonPropertyName("content")]
        public string Content { get; set; }

        [JsonPropertyName("embeds")]
        public List<EmbedDto> Embeds { get; set; } = new List<EmbedDto>();
    }
}
