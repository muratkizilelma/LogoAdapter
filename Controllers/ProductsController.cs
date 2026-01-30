using LogoAdapter.Api.Application.DTOs;
using LogoAdapter.Api.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LogoAdapter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ILogoSession _logoSession;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ILogoSession logoSession, ILogger<ProductsController> logger)
    {
        _logoSession = logoSession;
        _logger = logger;
    }

    /// <summary>
    /// Gets all products from Logo
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ProductDto>>>> GetProducts()
    {
        try
        {
            _logger.LogInformation("Getting products");

            var products = await _logoSession.GetProductsAsync();

            return Ok(ApiResponse<List<ProductDto>>.SuccessResult(
                products, 
                $"{products.Count} ürün bulundu"));
        }
        catch (TimeoutException ex)
        {
            _logger.LogError(ex, "Timeout while getting products");
            return StatusCode(408, ApiResponse<List<ProductDto>>.ErrorResult(
                "LG-TIMEOUT", 
                "İşlem zaman aşımına uğradı"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get products");
            return StatusCode(500, ApiResponse<List<ProductDto>>.ErrorResult(
                "LG-500", 
                ex.Message));
        }
    }
}
