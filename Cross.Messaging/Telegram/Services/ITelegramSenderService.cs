namespace Cross.Messaging.Telegram.Services;

public interface ITelegramSenderService
{
    /// <summary>
    /// Опубликовать в Telegram-канале.
    /// </summary>
    /// <returns>0 - публикация прошла успешно, 1 - опубликовано только изображение, 2 - ничего не опубликовано</returns>
    /// <param name="options">Опции</param>
    /// <param name="channelId">Получатель</param>
    /// <param name="post">Опубликовать для публикации</param>
    /// <param name="picture">URL изображения для публикации</param>
    public Task<int> PublishToTelegramChannel(TelegramOptions options, string channelId, string post, string picture);

    /// <summary>
    /// Отправить сообщение в Telegram-чат/channel
    /// </summary>
    /// <param name="options">Опции</param>
    /// <param name="msg">Текст сообщения</param>
    /// <param name="channelId">Получатель</param>
    public Task<bool> SendMessage(TelegramOptions options, string msg, string channelId);

    /// <summary>
    /// Отправить картинку в чат/канал Telegram
    /// </summary>
    /// <param name="options">Опции</param>
    /// <param name="picture">URL изображения для отправки</param>
    /// <param name="channelId">Получатель</param>
    public Task<bool> SendPicture(TelegramOptions options, string picture, string channelId);

    /// <summary>
    /// Отправить данные в чат/канал Telegram
    /// </summary>
    /// <param name="options">Опции</param>
    /// <param name="dataType">Тип данных (сообщение/картинка)</param>
    /// <param name="channelId">Получатель</param>
    /// <param name="data">Данные</param>
    Task SendData(TelegramOptions options, DataTypeEnum dataType, string channelId, string data);

    /// <summary>
    ///
    /// </summary>
    /// <param name="options">Опции</param>
    /// <param name="dataType">Тип данных (сообщение/картинка)</param>
    /// <param name="data">Данные</param>
    /// <param name="channelId">Получатель</param>
    /// <returns></returns>
    Task<bool> SendAsync(TelegramOptions options, DataTypeEnum dataType, string data, string channelId);
}
