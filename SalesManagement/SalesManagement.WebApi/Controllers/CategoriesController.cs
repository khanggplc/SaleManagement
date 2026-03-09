using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.Application.Abstractions;
using SalesManagement.Domain.Entities;

namespace SalesManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public CategoriesController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var data = await _context.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        var exists = await _context.Categories.AnyAsync(x => x.Name == request.Name.Trim(), cancellationToken);
        if (exists) return BadRequest("Category already exists.");

        var entity = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim()
        };

        _context.Categories.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(entity.Id);
    }

    public sealed class CreateCategoryRequest
    {
        public string Name { get; set; } = default!;
    }
}