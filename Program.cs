using System;

public class CustomList<T>
{
    private T[] _items;

    public int Count { get; private set; }
    public int Capacity => _items.Length;
    public bool IsEmpty => Count == 0;

   

    public CustomList()
    {
        _items = Array.Empty<T>();
        Count = 0;
    }

    public CustomList(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentException("Capacity mənfi ola bilməz");

        _items = new T[capacity];
        Count = 0;
    }

    public CustomList(params T[] items)
    {
        if (items == null)
            throw new ArgumentNullException(nameof(items));

        _items = new T[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            _items[i] = items[i];
        }
        Count = items.Length;
    }

    
    public void Add(T item)
    {
        if (Count == Capacity)
        {
            Resize();
        }

        _items[Count] = item;
        Count++;
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index == -1)
            return false;

        RemoveAt(index);
        return true;
    }

    public int IndexOf(T item)
    {
        for (int i = 0; i < Count; i++)
        {
            if (Equals(_items[i], item))
                return i;
        }
        return -1;
    }

    public bool Contains(T item)
    {
        return IndexOf(item) != -1;
    }

    public void Clear()
    {
        
        for (int i = 0; i < Count; i++)
        {
            _items[i] = default;
        }

        Count = 0;
    }

    public void PrintAll()
    {
        for (int i = 0; i < Count; i++)
        {
            Console.WriteLine(_items[i]);
        }
    }

    public void TrimExcess()
    {
        if (Count == Capacity)
            return;

        T[] newArray = new T[Count];

        for (int i = 0; i < Count; i++)
        {
            newArray[i] = _items[i];
        }

        _items = newArray;
    }

  

    public void Insert(int index, T item)
    {
        if (index < 0 || index > Count)
            throw new ArgumentOutOfRangeException("Index yanlışdır");

        if (Count == Capacity)
            Resize();

        for (int i = Count; i > index; i--)
        {
            _items[i] = _items[i - 1];
        }

        _items[index] = item;
        Count++;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException("Index yanlışdır");

        // sola sürüşdürmə
        for (int i = index; i < Count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _items[Count - 1] = default;
        Count--;
    }

    

    private void Resize()
    {
        int newCapacity;

        if (Capacity == 0)
            newCapacity = 4;
        else
            newCapacity = Capacity * 2;

        T[] newArray = new T[newCapacity];

        for (int i = 0; i < Count; i++)
        {
            newArray[i] = _items[i];
        }

        _items = newArray;
    }

   
}

class Program
{
    static void Main()
    {
        CustomList<int> list = new CustomList<int>();

        list.Add(10);
        list.Add(20);
        list.Add(30);

        list.Insert(1, 15);

        Console.WriteLine("---- LIST ----");
        list.PrintAll();

        Console.WriteLine($"Contains 20: {list.Contains(20)}");
        Console.WriteLine($"Index of 30: {list.IndexOf(30)}");

        list.Remove(15);
        list.RemoveAt(0);

        Console.WriteLine("---- AFTER REMOVE ----");
        list.PrintAll();

        list.TrimExcess();

        Console.WriteLine($"Count: {list.Count}, Capacity: {list.Capacity}");
    }
}