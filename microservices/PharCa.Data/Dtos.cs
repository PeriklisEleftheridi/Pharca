// A simple 'Data container' that travel between layers and services (API <> client)
namespace PharCa.Data;


// one row result that appears in a search brands response.
public sealed record BrandSearchResultDto(
    int BrandId,
    string BrandName,
    string CategoryName,
    string IngredientName,
    short? Quantity
);
// full details view of a brand
public sealed record BrandDetailsDto(
    string CategoryName,
    int BrandId,
    string BrandName,
    short? BrandQuantity,
    string? BrandDescription,
    int IngredientId,
    string IngredientName,
    string? Treatment,
    string? Conditions,
    string? Precautions,
    string? CommonSideEffects,
    string? SeriousSideEffects,
    string? Important
);
// For sell an item
public sealed record SellRequest(int Quantity);

// data after sell and the operation is successful 
public sealed record SellResult(
    int BrandId,
    string BrandName,
    int Sold,
    short? NewQuantity
);
// one item in the inventory list
public sealed record InventoryItemDto(
    int BrandId,
    string BrandName,
    short? Quantity
);
//set or change inventory quantity
public sealed record UpdateQuantityRequest(int Quantity);

//updating inventory quantity
public sealed record UpdateQuantityResult(
    int BrandId,
    string BrandName,
    short? Quantity
);
