namespace Manager_Console_App;

public class Manager<T> where T : BaseEntity
{
    private List<T> list = new List<T>();
    
    public void Add(T entity)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Id == entity.Id)
            {
                Console.WriteLine("Element zaten var");
                return;
            }
        }
        list.Add(entity);
        Console.WriteLine("Element elave edildi");
    }

    public void Remove(int id)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Id == id)
            {
                list.Remove(list[i]);
                Console.WriteLine("Element listden silindi");
                return;
            }
        }
        Console.WriteLine("Bele bir element listde yoxdur");
    }

    public T GetById(int id)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Id == id)
                return list[i];
        }
        Console.WriteLine("Bele bir element yoxdur");
        return null;
    }

    public void GetAll()
    {
        Console.WriteLine("Elementler: ");
        foreach (T element in list)
        {
            Console.WriteLine(element.Name);
        }
    }

    public void Update(T entity)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Id == entity.Id)
            {
                list[i] = entity;
                Console.WriteLine("Element guncellendi");
                return;
            }
        }
        Console.WriteLine("Bele bir element yoxdur");
    }
}