namespace Cross.Messaging.Email.Services;

/// <inheritdoc />
public class EmailSenderService : IEmailSenderService
{
    private readonly ILogger<EmailSenderService> _logger;
    private readonly MessagingEmailOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="EmailSenderService" /> class.
    /// </summary>
    /// <param name="logger">Logger for send operation events and errors.</param>
    /// <param name="options">Snapshot with email sender configuration.</param>
    public EmailSenderService(
        ILogger<EmailSenderService> logger,
        IOptionsSnapshot<MessagingEmailOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task SendAsync(string toName, string toEmail, string subject, string body, CancellationToken cancellationToken)
        => await SendAsync(
                toName,
                toEmail,
                subject,
                body,
                MailPriority.Normal,
                cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public async Task SendAsync(string toName, string toEmail, string subject, string body, MailPriority priority, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            throw new ArgumentException("Recipient email is required.", nameof(toEmail));
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("Subject is required.", nameof(subject));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Body is required.", nameof(body));
        }

        if (!string.IsNullOrWhiteSpace(_options.RecipientOverride))
        {
            toEmail = _options.RecipientOverride;
        }

        var fromAddress = new MailAddress(_options.FromUserAddress, _options.FromUserName);
        var toAddress = string.IsNullOrEmpty(toName)
            ? new MailAddress(toEmail)
            : new MailAddress(toEmail, toName);

        using var smtp = new SmtpClient
        {
            Host = _options.SmtpHost,
            Port = _options.SmtpPort,
            EnableSsl = _options.UseSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Credentials = new NetworkCredential(_options.SmtpLogin, _options.SmtpPassword),
            UseDefaultCredentials = false,
        };

        using var message = new MailMessage(fromAddress, toAddress)
        {
            Subject = subject,
            Body = body,
            IsBodyHtml = true,
            // ReplyToList = { new MailAddress() },
            Priority = priority,
        };
        AddConfiguredBccRecipients(message);

        await EmailSendLogging.RunSendAndLogAsync(
                async () =>
                {
#if NETSTANDARD2_1
                    await smtp.SendMailAsync(message).ConfigureAwait(false);
#else
                    await smtp.SendMailAsync(message, cancellationToken).ConfigureAwait(false);
#endif
                },
                _logger,
                toEmail)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task SendAsync(string toName, string toEmail, string subject, string textBody, string htmlBody, CancellationToken cancellationToken)
        => await SendAsync(
                toName,
                toEmail,
                subject,
                textBody,
                htmlBody,
                XMessagePriority.Normal,
                cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public async Task SendAsync(string toName, string toEmail, string subject, string textBody, string htmlBody, IReadOnlyCollection<IFormFile>? attachments, CancellationToken cancellationToken)
        => await SendAsync(
                toName,
                toEmail,
                subject,
                textBody,
                htmlBody,
                XMessagePriority.Normal,
                attachments,
                cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public async Task SendAsync(string toName, string toEmail, string subject, string textBody, string htmlBody, XMessagePriority priority, CancellationToken cancellationToken)
        => await SendAsync(
                toName,
                toEmail,
                subject,
                textBody,
                htmlBody,
                priority,
                null,
                cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public async Task SendAsync(string toName, string toEmail, string subject, string textBody, string htmlBody, XMessagePriority priority, IReadOnlyCollection<IFormFile> attachments, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            throw new ArgumentException("Recipient email is required.", nameof(toEmail));
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("Subject is required.", nameof(subject));
        }

        if (string.IsNullOrWhiteSpace(textBody))
        {
            throw new ArgumentException("Text body is required.", nameof(textBody));
        }

        if (string.IsNullOrWhiteSpace(htmlBody))
        {
            throw new ArgumentException("HTML body is required.", nameof(htmlBody));
        }

        if (!string.IsNullOrWhiteSpace(_options.RecipientOverride))
        {
            toEmail = _options.RecipientOverride;
        }

        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_options.FromUserName, _options.FromUserAddress));
        message.To.Add(new MailboxAddress(toName, toEmail));
        AddConfiguredBccRecipients(message);
        message.XPriority = priority;
        message.Subject = subject;
        // message.ReplyTo.Add(new MailboxAddress(_options.FromUserName, _options.FromUserAddress));

        var builder = new BodyBuilder
        {
            TextBody = textBody,
            HtmlBody = htmlBody,
        };

        // Note: add attachments, if exists
        if (attachments != null)
        {
            foreach (var attachment in attachments)
            {
                if (attachment != null && attachment.Length > 0)
                {
                    // Copy Stream to MemoryStream so MailKit can read it
                    var sourceStream = attachment.OpenReadStream();
                    await using (sourceStream.ConfigureAwait(false))
                    {
                        var memoryStream = new MemoryStream();
                        await sourceStream.CopyToAsync(memoryStream, cancellationToken).ConfigureAwait(false);
                        memoryStream.Position = 0;

                        var contentType = ContentType.Parse(attachment.ContentType ?? "application/octet-stream");
                        await builder.Attachments.AddAsync(attachment.FileName ?? "attachment", memoryStream, contentType, cancellationToken).ConfigureAwait(false);
                    }
                }
            }
        }

        // Note: mail clients choose whether to show HTML or plain text
        message.Body = builder.ToMessageBody();

        using var smtp = CreateMailKitSmtpClient();
        await smtp.ConnectAsync(_options.SmtpHost, _options.SmtpPort, _options.SecureSocket, cancellationToken).ConfigureAwait(false);
        if (smtp.Capabilities.HasFlag(MailKit.Net.Smtp.SmtpCapabilities.Authentication) &&
            !string.IsNullOrWhiteSpace(_options.SmtpLogin) &&
            !string.IsNullOrWhiteSpace(_options.SmtpPassword))
        {
            await smtp.AuthenticateAsync(_options.SmtpLogin, _options.SmtpPassword, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            await EmailSendLogging.RunSendAndLogAsync(
                    () => smtp.SendAsync(message, cancellationToken),
                    _logger,
                    toEmail,
                    attachments)
                .ConfigureAwait(false);
        }
        finally
        {
            await smtp.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async Task<Dictionary<string, string>> SendAsyncWithContentIds(string toName, string toEmail, string subject, string textBody, string htmlBody, IReadOnlyCollection<IFormFile>? attachments, IReadOnlyCollection<KeyValuePair<string, string>>? contentIdMap, CancellationToken cancellationToken)
        => await SendAsyncWithContentIds(
                toName,
                toEmail,
                subject,
                textBody,
                htmlBody,
                XMessagePriority.Normal,
                attachments,
                contentIdMap,
                cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<Dictionary<string, string>> SendAsyncWithContentIds(string toName, string toEmail, string subject, string textBody, string htmlBody, XMessagePriority priority, IReadOnlyCollection<IFormFile> attachments, IReadOnlyCollection<KeyValuePair<string, string>> contentIdMap, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            throw new ArgumentException("Recipient email is required.", nameof(toEmail));
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("Subject is required.", nameof(subject));
        }

        if (string.IsNullOrWhiteSpace(textBody))
        {
            throw new ArgumentException("Text body is required.", nameof(textBody));
        }

        if (string.IsNullOrWhiteSpace(htmlBody))
        {
            throw new ArgumentException("HTML body is required.", nameof(htmlBody));
        }

        if (!string.IsNullOrWhiteSpace(_options.RecipientOverride))
        {
            toEmail = _options.RecipientOverride;
        }

        var resultContentIdMap = new Dictionary<string, string>();

        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_options.FromUserName, _options.FromUserAddress));
        message.To.Add(new MailboxAddress(toName, toEmail));
        AddConfiguredBccRecipients(message);
        message.XPriority = priority;
        message.Subject = subject;

        var builder = new BodyBuilder
        {
            TextBody = textBody,
            HtmlBody = htmlBody,
        };

        // Add attachments with Content-ID, when provided
        if (attachments != null && contentIdMap != null)
        {
            var attachmentList = attachments.ToList();
            var contentIdList = contentIdMap.ToList();

            // Match files to Content-ID entries by index order
            for (var i = 0; i < attachmentList.Count && i < contentIdList.Count; i++)
            {
                var attachment = attachmentList[i];

                if (attachment is not { Length: > 0 })
                {
                    continue;
                }

                var (contentId, fileName) = contentIdList[i];
                resultContentIdMap[contentId] = fileName;

                // Copy Stream to MemoryStream so MailKit can read it
                var sourceStream = attachment.OpenReadStream();
                await using (sourceStream.ConfigureAwait(false))
                {
                    var memoryStream = new MemoryStream();
                    await sourceStream.CopyToAsync(memoryStream, cancellationToken).ConfigureAwait(false);
                    memoryStream.Position = 0;

                    var contentType = ContentType.Parse(attachment.ContentType ?? "application/octet-stream");
                    var attachmentEntity = await builder.Attachments.AddAsync(fileName, memoryStream, contentType, cancellationToken).ConfigureAwait(false);
                    attachmentEntity.ContentId = contentId;
                    attachmentEntity.ContentDisposition = new ContentDisposition(ContentDisposition.Attachment)
                    {
                        FileName = fileName
                    };
                }
            }
        }

        // Note: mail clients choose whether to show HTML or plain text
        message.Body = builder.ToMessageBody();

        using var smtp = CreateMailKitSmtpClient();
        await smtp.ConnectAsync(_options.SmtpHost, _options.SmtpPort, _options.SecureSocket, cancellationToken).ConfigureAwait(false);
        if (smtp.Capabilities.HasFlag(MailKit.Net.Smtp.SmtpCapabilities.Authentication) &&
            !string.IsNullOrWhiteSpace(_options.SmtpLogin) &&
            !string.IsNullOrWhiteSpace(_options.SmtpPassword))
        {
            await smtp.AuthenticateAsync(_options.SmtpLogin, _options.SmtpPassword, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            await EmailSendLogging.RunSendAndLogAsync(
                    () => smtp.SendAsync(message, cancellationToken),
                    _logger,
                    toEmail,
                    attachments)
                .ConfigureAwait(false);
        }
        finally
        {
            await smtp.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
        }

        return resultContentIdMap;
    }

    private MailKit.Net.Smtp.SmtpClient CreateMailKitSmtpClient()
        => new()
        {
            CheckCertificateRevocation = _options.CheckCertificateRevocation,
        };

    private void AddConfiguredBccRecipients(MimeMessage message)
    {
        if (_options.BccRecipients.Count == 0)
        {
            return;
        }

        foreach (var recipient in _options.BccRecipients.Where(recipient => !string.IsNullOrWhiteSpace(recipient?.Email)))
        {
            message.Bcc.Add(new MailboxAddress(recipient.Name, recipient.Email));
        }
    }

    private void AddConfiguredBccRecipients(MailMessage message)
    {
        if (_options.BccRecipients.Count == 0)
        {
            return;
        }

        foreach (var recipient in _options.BccRecipients.Where(recipient => !string.IsNullOrWhiteSpace(recipient?.Email)))
        {
            message.Bcc.Add(new MailAddress(recipient.Email, recipient.Name));
        }
    }
}
