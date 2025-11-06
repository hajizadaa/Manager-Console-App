namespace Manager_Console_App;

public class Product : BaseEntity
{
     public float Price { get; set; }

     public Product(string name, float price, int id)
     {
          base.Name = name;
          Price = price;
          Id = id;
     }
}