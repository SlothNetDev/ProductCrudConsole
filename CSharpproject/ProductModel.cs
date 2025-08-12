namespace CSharpproject;

public class ProductModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } 
    public string ProductDescription { get; set; }
    public decimal ProductPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}