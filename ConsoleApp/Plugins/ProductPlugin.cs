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
    
    // Os métodos abaixo simulam operações de leitura e escrita em um banco de dados.
    // Importante: descrições e comentários fazem parte do contexto enviado à IA (tokens).
    // Use descrições curtas, apenas quando realmente agregarem valor ao cenário. (Será necessário realizar pequenos testes).
    
    [KernelFunction("get_products")]
    [Description("Returns list of products")]
    public async Task<List<Product>> GetProductsAsync()
    {
        await Task.Delay(1);
        return _products;
    }
    
    [KernelFunction("get_states")]
    [Description("Gets the state of a particular product")]
    public async Task<Product?> GetStateAsync(
        [Description("The ID of the product")] int id
    )
    {
        await Task.Delay(1);
        return _products.FirstOrDefault(x => x.Id == id);
    }
    
    [KernelFunction("change_state")]
    [Description("Change the state of the product")]
    public async Task<Product?> ChangeStateAsync(
        [Description("The ID of the product")] int id,
        [Description("The content of the product to be modified")] Product model
    )
    {
        await Task.Delay(1);
        
        var product = _products.FirstOrDefault(x => x.Id == id);

        if (product is null)
            return null;
        
        product = new Product(product.Id, model.Title, model.IsActive, model.QuantityOnHand);

        return product;
    }
}

public record Product(int Id, string Title, bool IsActive, int QuantityOnHand);