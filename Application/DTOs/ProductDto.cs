namespace LogoAdapter.Api.Application.DTOs;

public class ProductDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Vat { get; set; }
    public int TrackingType { get; set; }
}
