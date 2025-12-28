using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharCa.Data;

public sealed class Category
{
    public int Id { get; set; } 
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(255)]
    public string? Dscr { get; set; }
}

public sealed class Ingredient
{
    public int Id { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Treatment { get; set; }
    public string? Conditions { get; set; }
    public string? Precautions { get; set; }
    public string? CommonSideEffects { get; set; }
    public string? SeriousSideEffects { get; set; }
    public string? Important { get; set; }
}

public sealed class Brand
{
    public int Id { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public int IngredientId { get; set; }

    public short? Quantity { get; set; }
    [MaxLength(500)]
    public string? Dscr { get; set; }

    public Category? Category { get; set; }
    public Ingredient? Ingredient { get; set; }
}
