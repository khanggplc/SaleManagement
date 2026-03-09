using System;
using System.Collections.Generic;
using System.Text;

namespace SalesManagement.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string SKU { get; set; } = default!;
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public int StockQuantity { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;
}
