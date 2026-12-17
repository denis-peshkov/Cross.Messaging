namespace Cross.Messaging.Telegram.Services;

public interface ITelegramSenderService
{
    /// <summary>
    /// Publish to a Telegram channel.
    /// </summary>
    /// <returns>0 — published successfully; 1 — only the image was published; 2 — nothing was published.</returns>
    /// <param name="channelId">Recipient chat/channel id.</param>
    /// <param name="post">Text to publish.</param>
    /// <param name="picture">Image URL to publish.</param>
    Task<int> PublishToTelegramChannel(string channelId, string post, string picture);

    /// <summary>
    /// Send a message to a Telegram chat/channel.
    /// </summary>
    /// <param name="msg">Message text.</param>
    /// <param name="channelId">Recipient chat/channel id.</param>
    Task<bool> SendMessage(string msg, string channelId);

    /// <summary>
    /// Send a picture to a Telegram chat/channel.
    /// </summary>
    /// <param name="picture">Image URL to send.</param>
    /// <param name="channelId">Recipient chat/channel id.</param>
    Task<bool> SendPicture(string picture, string channelId);

    /// <summary>
    /// Send data to a Telegram chat/channel.
    /// </summary>
    /// <param name="dataType">Data type (message/picture).</param>
    /// <param name="channelId">Recipient chat/channel id.</param>
    /// <param name="data">Payload.</param>
    Task SendData(DataTypeEnum dataType, string channelId, string data);

    /// <summary>
    /// Send a message or picture via Telegram Bot API.
    /// </summary>
    /// <param name="dataType">Data type (message/picture).</param>
    /// <param name="data">Payload.</param>
    /// <param name="channelId">Recipient chat/channel id.</param>
    /// <returns><see langword="true" /> when the send succeeded.</returns>
    Task<bool> SendAsync(DataTypeEnum dataType, string data, string channelId);
}
