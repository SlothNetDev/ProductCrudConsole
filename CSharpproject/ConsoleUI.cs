namespace CSharpproject;

public class ConsoleUi(ProductService service)
{
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\nProduct Management System");
            Console.WriteLine("1. List all products");
            Console.WriteLine("2. Add product");
            Console.WriteLine("3. Update product");
            Console.WriteLine("4. Delete product");
            Console.WriteLine("5. Exit");
            Console.Write("\nSelect an option: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1": 
                    ListProducts();
                    break;
                case "2":
                    AddProduct();
                    break;
                case "3":
                    UpdateProduct();
                    break;
                case "4":
                    DeleteProduct();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option. TRY AGAIN\n");
                    break;
            }
        }
    }


    private void ListProducts()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        var productsList = service.GetAllProducts();
        if (productsList.Count == 0)
        {
            Console.WriteLine("No products found\n");
            return;
        }

        foreach (var product in productsList)
        {
            Console.WriteLine($"ID: {product.ProductId}\n" +
                              $"Name: {product.ProductName}\n" +
                              $"Description: {product.ProductDescription}\n" +
                              $"Price: {product.ProductPrice}\n");
        }

        Console.ResetColor();
    }

    private void AddProduct()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("\nEnter product Name: ");
        string name = Console.ReadLine()!;

        Console.Write("\nEnter product Description: ");
        string description = Console.ReadLine();
        
        Console.Write("\nEnter product Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out var price))
        {
            Console.WriteLine("Invalid price Format\n");
        }

        try
        {
            service.CreateProduct(name, description, price);
        }
        catch(ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        Console.ResetColor();
    }

    private void UpdateProduct()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("\nEnter product Id: ");
        if(!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid Id Format");
        }
        
        Console.Write("\nEnter product Name: ");
        string? name = Console.ReadLine()!;

        Console.Write("\nEnter product Description: ");
        string? description = Console.ReadLine();
        
        Console.Write("\nEnter product Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out var price))
        {
            Console.WriteLine("Invalid price Format");
        }

        try
        {
            service.UpdateProduct(id,name, description, price);
        }
        catch(ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        Console.ResetColor();
    }

    private void DeleteProduct()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Enter product Id: ");
        if(!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid Id Format");
        }
        try
        {
            service.DeleteProduct(id);
        }
        catch(ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        Console.ResetColor();
    }

    private void GetProductsById()
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write("Enter product Id: ");
        if(!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Invalid Id Format");
        }

        var product = service.GetProductsId(id);
        
        Console.WriteLine($"ID: {product.ProductId}\n" +
                          $"Name: {product.ProductName}\n" +
                          $"Description: {product.ProductDescription}\n" +
                          $"Price: {product.ProductPrice}\n");
        
        Console.ResetColor();
    }
}