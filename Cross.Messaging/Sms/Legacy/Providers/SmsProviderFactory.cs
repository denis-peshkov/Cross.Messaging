namespace Cross.Messaging.Sms.Legacy.Providers;

public static class SmsProviderFactory
{
    public static ILegacySmsProvider GetProvider(LegacySmsOptions smsOptions, string phoneNumber, IEnumerable<ILegacySmsProvider> providers)
    {
        var (providerType, providerOptions) = GetProviderByPhonePrefix(smsOptions, phoneNumber);

        var provider = providers.FirstOrDefault(x => x.GetProviderType() == providerType);

        if (provider == null)
        {
            throw new NotSupportedException("Implementation for picked provider is not found!");
        }

        provider.ProviderOptions = providerOptions;

        return provider;
    }

    private static (SmsProviderEnum, ProviderOptions) GetProviderByPhonePrefix(LegacySmsOptions options, string phoneNumber)
    {
        phoneNumber = phoneNumber.Replace("+", "");
        var nameAndPrefixes = options.Providers.Select(p => (p.Name, p.Prefixes));
        var providerType = GetProviderTypeFromString(options.ProviderDefault);
        var providerOptions = options.Providers.First(x => x.Name == options.ProviderDefault);

        foreach (var (providerName, prefixesInString) in nameAndPrefixes)
        {
            if (providerName == options.ProviderDefault || string.IsNullOrEmpty(prefixesInString))
                continue;

            var sortedPrefixArray = AddZeros(prefixesInString.Split(',')).OrderByDescending(x => x);

            foreach (var prefix in sortedPrefixArray)
            {
                if (phoneNumber.StartsWith(prefix.TrimStart('0')))
                {
                    providerType = GetProviderTypeFromString(providerName);
                    providerOptions = options.Providers.First(x => x.Name == providerName);
                    break;
                }
            }
        }

        return (providerType, providerOptions);
    }

    private static SmsProviderEnum GetProviderTypeFromString(string providerName)
    {
        return (SmsProviderEnum)Enum.Parse(typeof(SmsProviderEnum), providerName);
    }

    private static string[] AddZeros(string[] inputArray)
    {
        for (int i = 0; i < inputArray.Length; i++)
        {
            inputArray[i] = inputArray[i].Trim().Replace("+", "");
            int lengthDiff = 4 - inputArray[i].Length;
            if (lengthDiff > 0)
            {
                inputArray[i] = new string('0', lengthDiff) + inputArray[i];
            }
        }

        return inputArray;
    }
}
