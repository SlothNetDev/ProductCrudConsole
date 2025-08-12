namespace CSharpproject;

public class ProductRepository
{
    private List<ProductModel> _products;
    private int _nextId;

    public ProductRepository()
    {
        _products = new List<ProductModel>();
        _nextId = 1;
    }
    
    public void Add(ProductModel item)
    {
        item.ProductId = _nextId;
        _products.Add(item);
    }

    public List<ProductModel> GetAllProducts()
    {
        return _products;
    }

    public ProductModel GetProductById(int id)
    {
        return _products.FirstOrDefault(x => x.ProductId == id)!;
    }

    public void UpdateProduct(ProductModel item)
    {
        var exisiting = GetProductById(item.ProductId);
        if (exisiting is not null)
        {
            exisiting.ProductName = item.ProductName;
            exisiting.ProductDescription = item.ProductDescription;
            exisiting.ProductPrice = item.ProductPrice;
        }
    }

    public void DeleteProduct(int id)
    {
        var exisiting = GetProductById(id);
        if (exisiting is not null)
        {
            _products.Remove(exisiting);
        }
    }

}