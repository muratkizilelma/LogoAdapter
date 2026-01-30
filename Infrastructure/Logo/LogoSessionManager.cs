using LogoAdapter.Api.Application.DTOs;
using LogoAdapter.Api.Application.Interfaces;
using LogoAdapter.Api.Infrastructure.Concurrency;
using Microsoft.Extensions.Options;

namespace LogoAdapter.Api.Infrastructure.Logo;

public class LogoSessionManager : ILogoSession
{
    private readonly LogoConnectionOptions _options;
    private readonly LogoSemaphore _semaphore;
    private readonly ILogger<LogoSessionManager> _logger;

    public LogoSessionManager(
        IOptions<LogoConnectionOptions> options,
        LogoSemaphore semaphore,
        ILogger<LogoSessionManager> logger)
    {
        _options = options.Value;
        _semaphore = semaphore;
        _logger = logger;

        // Logo DLL yolu bilgisini logla
        if (!string.IsNullOrEmpty(_options.DllPath))
        {
            _logger.LogInformation("Logo DLL Path: {DllPath}", _options.DllPath);
            
            if (!File.Exists(_options.DllPath))
            {
                _logger.LogWarning("Logo DLL dosyası bulunamadı: {DllPath}. COM kaydı yapıldığından emin olun.", 
                    _options.DllPath);
            }
        }
        else
        {
            _logger.LogWarning("Logo DllPath yapılandırılmamış. appsettings.json -> Logo.DllPath ayarını kontrol edin.");
        }
    }

    public async Task<bool> TestConnectionAsync(LoginRequest request)
    {
        return await _semaphore.ExecuteAsync(async () =>
        {
            try
            {
                _logger.LogInformation("Testing Logo connection for firm {FirmNo}, period {Period}", 
                    request.FirmNo, request.Period);

                // TODO: Implement actual LogoObjects connection
                // Example:
                // var logoObject = new LOBJECTS.LOBJECTSClass();
                // logoObject.Connect(request.Username, request.Password);
                // logoObject.SetFirm(request.FirmNo, request.Period);
                // var connected = logoObject.IsConnected;
                // logoObject.Disconnect();
                
                await Task.Delay(100); // Simulate async operation
                
                _logger.LogInformation("Logo connection test successful");
                return true;
            }
            catch (Exception ex)
            {
                var (errorCode, message) = LogoErrorMapper.MapException(ex);
                _logger.LogError(ex, "Logo connection test failed: {ErrorCode} - {Message}", errorCode, message);
                return false;
            }
        });
    }

    public async Task<List<ProductDto>> GetProductsAsync()
    {
        return await _semaphore.ExecuteAsync(async () =>
        {
            try
            {
                _logger.LogInformation("Getting products from Logo");

                var products = new List<ProductDto>();

                // TODO: Implement actual LogoObjects product retrieval
                // Example:
                // var logoObject = new LOBJECTS.LOBJECTSClass();
                // logoObject.Connect(user, pass);
                // var items = logoObject.GetItems();
                // foreach (var item in items)
                // {
                //     products.Add(new ProductDto
                //     {
                //         Code = item.Code,
                //         Name = item.Name,
                //         Unit = item.Unit,
                //         Vat = item.Vat,
                //         TrackingType = item.TrackingType
                //     });
                // }
                // logoObject.Disconnect();

                await Task.Delay(100); // Simulate async operation

                _logger.LogInformation("Retrieved {Count} products from Logo", products.Count);
                return products;
            }
            catch (Exception ex)
            {
                var (errorCode, message) = LogoErrorMapper.MapException(ex);
                _logger.LogError(ex, "Failed to get products: {ErrorCode} - {Message}", errorCode, message);
                throw;
            }
        });
    }
}
