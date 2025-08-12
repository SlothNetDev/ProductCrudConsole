namespace CSharpproject;

class Program
{
    static void Main(string[] args)
    {
        var repository = new ProductRepository();
        var service = new ProductService(repository);
        var ui = new ConsoleUi(service);
        ui.Run();


        Console.ReadLine();
    }
}
