namespace LogoAdapter.Api.Infrastructure.Logo;

public static class LogoErrorMapper
{
    private static readonly Dictionary<string, string> ErrorMessages = new()
    {
        { "LG-240", "Stok kodu bulunamadı" },
        { "LG-401", "Oturum açma başarısız" },
        { "LG-500", "Logo işlem hatası" },
        { "LG-TIMEOUT", "İşlem zaman aşımına uğradı" },
        { "LG-COM", "COM nesnesi oluşturulamadı" }
    };

    public static string GetErrorMessage(string errorCode)
    {
        return ErrorMessages.TryGetValue(errorCode, out var message) 
            ? message 
            : "Bilinmeyen hata";
    }

    public static (string Code, string Message) MapException(Exception ex)
    {
        // COM exception handling
        if (ex is System.Runtime.InteropServices.COMException comEx)
        {
            return comEx.ErrorCode switch
            {
                -2147467259 => ("LG-401", "Logo oturum açma başarısız"),
                _ => ("LG-COM", $"COM hatası: {comEx.Message}")
            };
        }

        // Timeout
        if (ex is TimeoutException)
        {
            return ("LG-TIMEOUT", "İşlem zaman aşımına uğradı");
        }

        // Generic
        return ("LG-500", ex.Message);
    }
}
