using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.Application.Abstractions;
using SalesManagement.Domain.Entities;

namespace SalesManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public ProductsController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var data = await _context.Products
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.SKU,
                x.Price,
                x.Cost,
                x.StockQuantity,
                x.CategoryId
            })
            .ToListAsync(cancellationToken);

        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var categoryExists = await _context.Categories.AnyAsync(x => x.Id == request.CategoryId, cancellationToken);
        if (!categoryExists) return BadRequest("CategoryId does not exist.");

        var skuExists = await _context.Products.AnyAsync(x => x.SKU == request.SKU, cancellationToken);
        if (skuExists) return BadRequest("SKU already exists.");

        var entity = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            SKU = request.SKU.Trim(),
            Price = request.Price,
            Cost = request.Cost,
            StockQuantity = request.StockQuantity,
            CategoryId = request.CategoryId
        };

        _context.Products.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAll), new { id = entity.Id }, entity.Id);
    }

    public sealed class CreateProductRequest
    {
        public string Name { get; set; } = default!;
        public string SKU { get; set; } = default!;
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public Guid CategoryId { get; set; }
    }
}