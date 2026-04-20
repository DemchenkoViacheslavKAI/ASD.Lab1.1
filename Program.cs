using System;

// =====================================================
// ЗАВДАННЯ ПЕРШОГО РІВНЯ: Черга (QueueArray)
// =====================================================

class QueueArray
{
    private string[] _data;
    private int _head;
    private int _tail;
    private int _count;
    private int _capacity;

    public QueueArray(int capacity = 16)
    {
        _capacity = capacity;
        _data = new string[_capacity];
        _head = 0;
        _tail = 0;
        _count = 0;
    }

    public bool IsEmpty() => _count == 0;

    public void Enqueue(string item)
    {
        if (_count == _capacity)
        {
            // Динамічне розширення масиву
            int newCapacity = _capacity * 2;
            string[] newData = new string[newCapacity];
            for (int i = 0; i < _count; i++)
                newData[i] = _data[(_head + i) % _capacity];
            _data = newData;
            _head = 0;
            _tail = _count;
            _capacity = newCapacity;
        }
        _data[_tail] = item;
        _tail = (_tail + 1) % _capacity;
        _count++;
    }

    public string Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Черга порожня!");
        string item = _data[_head];
        _data[_head] = null;
        _head = (_head + 1) % _capacity;
        _count--;
        return item;
    }

    public int Count => _count;

    public void Print(string label = "Черга")
    {
        if (IsEmpty())
        {
            Console.WriteLine($"{label}: [порожня]");
            return;
        }
        Console.Write($"{label}: [ ");
        for (int i = 0; i < _count; i++)
            Console.Write($"{_data[(_head + i) % _capacity]} ");
        Console.WriteLine("]");
    }
}

// =====================================================
// ЗАВДАННЯ ДРУГОГО РІВНЯ: Стек (StackLinked) + enum імен
// =====================================================

enum Name
{
    // Непарні значення (1,3,5,...) — чоловічі імена
    Олег   = 1,
    Іван   = 3,
    Микола = 5,
    Андрій = 7,
    Петро  = 9,
    Дмитро = 11,

    // Парні значення (2,4,6,...) — жіночі імена
    Олена  = 2,
    Марія  = 4,
    Ірина  = 6,
    Наталя = 8,
    Оксана = 10,
    Тетяна = 12
}

class Node
{
    public Name Data;
    public Node Next;

    public Node(Name data, Node next = null)
    {
        Data = data;
        Next = next;
    }
}

class StackLinked
{
    private Node _top;

    public bool IsEmpty() => _top == null;

    public void Push(Name value)
    {
        _top = new Node(value, _top);
    }

    public Name Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек порожній!");
        Name value = _top.Data;
        _top = _top.Next;
        return value;
    }

    public void Print(string label = "Стек (від вершини)")
    {
        if (IsEmpty())
        {
            Console.WriteLine($"{label}: [порожній]");
            return;
        }
        Console.Write($"{label}: [ ");
        Node current = _top;
        while (current != null)
        {
            Console.Write($"{current.Data} ");
            current = current.Next;
        }
        Console.WriteLine("]");
    }
}

// =====================================================
// ГОЛОВНИЙ МЕТОД — усі три рівні
// =====================================================

class Program
{
    static bool IsFemale(Name name) => ((int)name % 2 == 0);

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ── РІВЕНЬ 1: QueueArray ─────────────────────────
        Console.WriteLine("=== РІВЕНЬ 1: Черга (QueueArray) ===\n");

        QueueArray queue = new QueueArray();

        // Додаємо 5+ рядкових елементів
        string[] words = { "Apple", "Banana", "Cherry", "Date", "Elderberry", "Fig" };
        foreach (var w in words)
        {
            queue.Enqueue(w);
            Console.WriteLine($"  Enqueue: {w}");
        }

        Console.WriteLine();
        queue.Print("Після додавання");

        Console.WriteLine("\nВидалення 3 елементів (Dequeue):");
        for (int i = 0; i < 3; i++)
            Console.WriteLine($"  Dequeue -> {queue.Dequeue()}");

        Console.WriteLine();
        queue.Print("Після видалення");

        // ── РІВЕНЬ 2: StackLinked + enum ─────────────────
        Console.WriteLine("\n=== РІВЕНЬ 2: Стек (StackLinked) + enum імен ===\n");

        StackLinked stack = new StackLinked();

        // Додаємо 6+ елементів, чергуючи чол/жін
        Name[] names = {
            Name.Олег,   // непарне — чоловіче
            Name.Олена,  // парне   — жіноче
            Name.Іван,   // непарне — чоловіче
            Name.Марія,  // парне   — жіноче
            Name.Микола, // непарне — чоловіче
            Name.Ірина,  // парне   — жіноче
            Name.Андрій  // непарне — чоловіче
        };

        foreach (var n in names)
        {
            stack.Push(n);
            string gender = IsFemale(n) ? "жін." : "чол.";
            Console.WriteLine($"  Push: {n} ({gender}, значення={(int)n})");
        }

        Console.WriteLine();
        stack.Print("Після додавання");

        Console.WriteLine("\nВидалення 3 елементів (Pop):");
        for (int i = 0; i < 3; i++)
        {
            Name popped = stack.Pop();
            Console.WriteLine($"  Pop -> {popped}");
        }

        Console.WriteLine();
        stack.Print("Після видалення");

        // ── РІВЕНЬ 3: Переміщення зі стеку у дві черги ───
        Console.WriteLine("\n=== РІВЕНЬ 3: Переміщення стек → черги ===\n");

        // Новий стек, заповнений наново
        StackLinked stack3 = new StackLinked();
        Name[] names3 = {
            Name.Петро,  Name.Наталя,
            Name.Дмитро, Name.Тетяна,
            Name.Олег,   Name.Оксана,
            Name.Іван,   Name.Марія
        };

        Console.WriteLine("Заповнюємо стек:");
        foreach (var n in names3)
        {
            stack3.Push(n);
            Console.WriteLine($"  Push: {n} ({((int)n % 2 == 0 ? "жін." : "чол.")})");
        }

        Console.WriteLine();
        stack3.Print("Стек перед обробкою");

        QueueArray femaleQueue = new QueueArray();
        QueueArray maleQueue   = new QueueArray();

        Console.WriteLine("\nПереміщення елементів:");
        while (!stack3.IsEmpty())
        {
            Name popped = stack3.Pop();
            if (IsFemale(popped))
            {
                femaleQueue.Enqueue(popped.ToString());
                Console.WriteLine($"  Pop {popped} -> жіноча черга");
            }
            else
            {
                maleQueue.Enqueue(popped.ToString());
                Console.WriteLine($"  Pop {popped} -> чоловіча черга");
            }
        }

        Console.WriteLine();
        stack3.Print("Стек після обробки");
        Console.WriteLine();
        femaleQueue.Print("Жіночі імена");
        maleQueue.Print("Чоловічі імена");

        Console.WriteLine("\n=== Виконання завершено ===");
    }
}