using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace DemoGRPCProductService.Services;

public class ProductService : ProductProtoService.ProductProtoServiceBase
{
    private readonly static List<Product> _products = [];

    public override async Task<Product?> GetProduct(GetProductRequest request, ServerCallContext context)
    {
        var product = _products.FirstOrDefault(p => p.Id.Equals(request.Id));
        if (product == null)
            return null;
        
        return product;
    }

    public override async Task<ProductListResponse> ListProducts(Empty request, ServerCallContext context)
    {
        var response = new ProductListResponse();
        response.Products.AddRange(_products);
        
        return response;
    }

    public override async Task<Product> CreateProduct(CreateProductRequest request, ServerCallContext context)
    {
        var response = new Product()
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price
        };

        _products.Add(response);
        return response;
    }

    public override async Task<Product?> UpdateProduct(UpdateProductRequest request, ServerCallContext context)
    {
        var product = _products.FirstOrDefault(p => p.Id.Equals(request.Id));
        if (product == null)
            return null;
        
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;

        return product;
    }

    public override async Task<Empty> DeleteProduct(DeleteProductRequest request, ServerCallContext context)
    {
        var product = _products.FirstOrDefault(p => p.Id.Equals(request.Id));
        if (product == null)
            return new Empty();
        _products.Remove(product);
        return new Empty();
    }
}
