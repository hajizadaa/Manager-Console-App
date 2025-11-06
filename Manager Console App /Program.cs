namespace Manager_Console_App;

class Program
{
    static void Main(string[] args)
    {
        Manager<Product> manager = new Manager<Product>();
        Product product = new Product("Alma", 2, 1421);
        manager.Add(product);
        manager.Update(new Product("Armud", 10, 1421));
        manager.GetAll();
        Console.WriteLine(manager.GetById(1421));
    }
}