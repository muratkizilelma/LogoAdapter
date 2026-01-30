using LogoAdapter.Api.Application.DTOs;

namespace LogoAdapter.Api.Application.Interfaces;

public interface ILogoSession
{
    /// <summary>
    /// Tests Logo connection with provided credentials
    /// </summary>
    Task<bool> TestConnectionAsync(LoginRequest request);

    /// <summary>
    /// Gets all products from Logo
    /// </summary>
    Task<List<ProductDto>> GetProductsAsync();
}
