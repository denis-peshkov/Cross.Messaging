namespace Cross.Messaging.Discord.Dtos
{
    public class EmbedDto
    {
        [JsonPropertyName("author")]
        public AuthorDto Author { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("color")]
        public virtual int Color { get; set; }

        [JsonPropertyName("fields")]
        public List<FieldDto> Fields { get; set; }

        [JsonPropertyName("thumbnail")]
        public ThumbnailDto Thumbnail { get; set; }

        [JsonPropertyName("image")]
        public ImageDto Image { get; set; }

        [JsonPropertyName("footer")]
        public FooterDto Footer { get; set; }

    }
}
