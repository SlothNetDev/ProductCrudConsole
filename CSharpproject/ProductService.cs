namespace CSharpproject;

public class ProductService(ProductRepository products)
{
    public void CreateProduct(string productName, string productDescription, decimal productPrice)
    {
        bool isValid = false;
        do
        {
            if (string.IsNullOrEmpty(productName))
            {
                Console.WriteLine("Please enter a product Name");
            }
            else if (productName.Length > 120)
            {
                Console.WriteLine("Product Name is too long, cannot be more than 120 characters");
            }
            else if (productDescription.Length > 2000)
            {
                Console.WriteLine("Product Description is too long, cannot be more than 2000 characters");
            }
            else if (!decimal.TryParse(Console.ReadLine(), out productPrice))
            {
                Console.WriteLine("Invalid Price Format!");
            }
            else if (productPrice <= 0)
            {
                Console.WriteLine("Product Price must be greater than zero");
            }
            else if (productPrice > 1_000_000)
            {
                Console.WriteLine("Product Price must not be greater than 1,000,000");
            }
            else
            {
                // All validation passed
                isValid = true;
                Console.WriteLine("\n\nProduct Created: ");
                Console.WriteLine($"Name: {productName}\n" +
                                  $"Description: {productDescription}\n" +
                                  $"Price: {productPrice}\n");
            }
    
            Console.WriteLine(); 
        } while (!isValid);
        
        var product = new ProductModel()
        {
            ProductName = productName,
            ProductDescription = productDescription,
            ProductPrice = productPrice,
            CreatedAt = DateTime.UtcNow
        };
        products.Add(product);
    }

    public ProductModel GetProductsId(int id)
    {
        return products.GetProductById(id);
    }

    public List<ProductModel> GetAllProducts()
    {
        return products.GetAllProducts();
    }

    public void UpdateProduct(int id, string? productName, string? productDescription, decimal? productPrice)
    {
        bool isValid = false;
        do
        {
            if (id < 0)
            {
                Console.WriteLine("Id Cannot be less than zero");
            }
            else if (productName!.Length > 120)
            {
                Console.WriteLine("Product Name is too long, Cannot be more than 120 characters");
            }
            else if (productDescription!.Length > 2000)
            {
                Console.WriteLine("Product Description is too long, Cannot be more than 2000 characters");
            }
            else if (productPrice <= 0)
            {
                Console.WriteLine("Product Price must be greater than zero");
            }
            else if (productPrice > 1_000_000)
            {
                Console.WriteLine("Product Price must be greater than 1,000,000");
            }
            else
            {
                isValid = true;
                Console.WriteLine("\n\nProduct Updated: ");
                Console.WriteLine($"ID: {id}\n" +
                                  $"Name: {productName}\n" +
                                  $"Description: {productDescription}\n" +
                                  $"Price: {productPrice}\n");
            }
        }while(!isValid);
        var productUpdate = new ProductModel()
        {
            ProductId = id,
            ProductName = productName,
            ProductDescription = productDescription,
            ProductPrice = (decimal)productPrice!,
            UpdatedAt = DateTime.UtcNow
        };
        products.UpdateProduct(productUpdate);
    }

    public void DeleteProduct(int id)
    {
        products.DeleteProduct(id);
    }
}