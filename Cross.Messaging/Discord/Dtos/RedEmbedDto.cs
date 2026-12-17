namespace Cross.Messaging.Discord.Dtos
{
    public class RedEmbedDto : EmbedDto
    {
        public override int Color => int.Parse("E7421F", NumberStyles.HexNumber);
    }
}
