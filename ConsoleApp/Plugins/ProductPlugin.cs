using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace ConsoleApp.Plugins;

public class ProductPlugin
{
    private readonly List<Product> _products =
    [
        new (1, "Mousepad", true, 10),
        new (2, "Mouse", true, 8),
        new (3, "Teclado", true, 1),
        new (4, "Braço Articulado", false, 0),
        new (5, "Monitor", true, 5)
    ];
    
    // Simula a busca de registros no banco de dados.
    [KernelFunction("get_products")]
    [Description("Returns list of products")]
    public async Task<List<Product>> GetProductsAsync()
    {
        await Task.Delay(1);
        return _products;
    }
}

public record Product(int Id, string Title, bool IsActive, int QuantityOnHand);