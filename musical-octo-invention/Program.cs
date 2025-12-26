//Задание 1
//Создайте класс Океанариум. Он должен содержать 
//информацию о жителях Океанариума. Создайте классы 
//для каждого жителя Океанариума. Они должны содер
//жать информацию о конкретном морском существе. Ре
//ализуйте поддержку итератора для класса Океанариум. 
//Протестируйте возможность использования foreach для 
//Океанариума.

using System;

class SeaCreature
{
    public string Name { get; set; }

    public SeaCreature(string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return Name;
    }
}

class Oceanarium : IEnumerable<SeaCreature>
{
    private List<SeaCreature> creatures = new List<SeaCreature>();

    public void Add(SeaCreature creature)
    {
        creatures.Add(creature);
    }

    public IEnumerator<SeaCreature> GetEnumerator()
    {
        return creatures.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        Oceanarium oceanarium = new Oceanarium();
        oceanarium.Add(new SeaCreature("Акула"));
        oceanarium.Add(new SeaCreature("Дельфин"));
        oceanarium.Add(new SeaCreature("Осьминог"));

        foreach (SeaCreature creature in oceanarium)
        {
            Console.WriteLine(creature);
        }
    }
}

//Задание 2
//Создайте класс Футбольная Команда. Он должен со
//держать информацию о игроках футбольной команды. 
//Реализуйте поддержку итератора для класса Футбольная 
//Команда. Протестируйте возможность использования 
//foreach для Футбольной Команды.

using System;

class Player
{
    public string Name { get; set; }

    public Player(string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return Name;
    }
}

class FootballTeam : IEnumerable<Player>
{
    private List<Player> players = new List<Player>();

    public void Add(Player player)
    {
        players.Add(player);
    }

    public IEnumerator<Player> GetEnumerator()
    {
        return players.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        FootballTeam team = new FootballTeam();
        team.Add(new Player("Месси"));
        team.Add(new Player("Роналду"));

        foreach (Player player in team)
        {
            Console.WriteLine(player);
        }
    }
}

//Задание 3
//Создайте класс Кафе. Он должен содержать информа
//цию о работниках кафе. Реализуйте поддержку итератора 
//для класса Кафе. Протестируйте возможность использо
//вания foreach для Кафе.

using System;

class Worker
{
    public string Name { get; set; }

    public Worker(string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return Name;
    }
}

class Cafe : IEnumerable<Worker>
{
    private List<Worker> workers = new List<Worker>();

    public void Add(Worker worker)
    {
        workers.Add(worker);
    }

    public IEnumerator<Worker> GetEnumerator()
    {
        return workers.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        Cafe cafe = new Cafe();
        cafe.Add(new Worker("Бариста"));
        cafe.Add(new Worker("Официант"));

        foreach (Worker worker in cafe)
        {
            Console.WriteLine(worker);
        }
    }
}

//Задание 1
//Создайте generic версию метода вычисления макси
//мума из трёх чисел.

using System;

class Program
{
    static T Max<T>(T a, T b, T c) where T : IComparable<T>
    {
        T max = a;
        if (b.CompareTo(max) > 0) max = b;
        if (c.CompareTo(max) > 0) max = c;
        return max;
    }

    static void Main()
    {
        Console.WriteLine(Max(3, 7, 5));
    }
}

//Задание 2
//Создайте generic версию метода вычисления мини
//мума из трёх чисел.

using System;

class Program
{
    static T Min<T>(T a, T b, T c) where T : IComparable<T>
    {
        T min = a;
        if (b.CompareTo(min) < 0) min = b;
        if (c.CompareTo(min) < 0) min = c;
        return min;
    }

    static void Main()
    {
        Console.WriteLine(Min(3, 7, 5));
    }
}

//Задание 3
//Создайте generic версию метода поиска суммы эле
//ментов в массиве.

using System;

class Program
{
    static T Sum<T>(T[] array)
    {
        dynamic sum = default(T);
        foreach (T item in array)
        {
            sum += (dynamic)item;
        }
        return sum;
    }

    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4 };
        Console.WriteLine(Sum(numbers));
    }
}

//Задание 4
//Создайте generic класс Стека. Реализуйте стандартные 
//методы и свойства для работы стека:
//■ pop;
//■ push;
//■ peek;
//■ count.

using System;

class MyStack<T>
{
    private List<T> items = new List<T>();

    public int Count => items.Count;

    public void Push(T item)
    {
        items.Add(item);
    }

    public T Pop()
    {
        T item = items[^1];
        items.RemoveAt(items.Count - 1);
        return item;
    }

    public T Peek()
    {
        return items[^1];
    }
}

class Program
{
    static void Main()
    {
        MyStack<int> stack = new MyStack<int>();
        stack.Push(10);
        stack.Push(20);

        Console.WriteLine(stack.Pop());
        Console.WriteLine(stack.Peek());
    }
}

//Задание 5
//Создайте generic класс Очередь. Реализуйте стандарт
//ные методы и свойства для работы очереди:
//■ enqueue;
//■ dequeue;
//■ peek;
//■ count.

using System;

class MyQueue<T>
{
    private Queue<T> queue = new Queue<T>();

    public int Count => queue.Count;

    public void Enqueue(T item)
    {
        queue.Enqueue(item);
    }

    public T Dequeue()
    {
        return queue.Dequeue();
    }

    public T Peek()
    {
        return queue.Peek();
    }
}

class Program
{
    static void Main()
    {
        MyQueue<string> queue = new MyQueue<string>();
        queue.Enqueue("Первый");
        queue.Enqueue("Второй");

        Console.WriteLine(queue.Dequeue());
    }
}

//Задание 1
//Создайте класс Алфавит. Он должен содержать буквы 
//английского алфавита. Реализуйте поддержку итератора. 
//Протестируйте возможность использования foreach для 
//класса алфавита.

using System;

class Alphabet : IEnumerable<char>
{
    public IEnumerator<char> GetEnumerator()
    {
        for (char c = 'A'; c <= 'Z'; c++)
            yield return c;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        Alphabet alphabet = new Alphabet();

        foreach (char letter in alphabet)
        {
            Console.Write(letter + " ");
        }
    }
}

//Задание 2
//Создайте класс Дом. Он должен содержать информа
//цию о квартирах внутри дома. Создайте класс Квартира. 
//Он должен содержать информацию о жильцах квартиры. 
//Реализуйте поддержку итератора для класса Дом и класса 
//Квартира. Протестируйте возможность использования 
//foreach для класса Дом и Квартира.

using System;

class Apartment : IEnumerable<string>
{
    private List<string> residents = new List<string>();

    public void AddResident(string name)
    {
        residents.Add(name);
    }

    public IEnumerator<string> GetEnumerator()
    {
        return residents.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class House : IEnumerable<Apartment>
{
    private List<Apartment> apartments = new List<Apartment>();

    public void AddApartment(Apartment apartment)
    {
        apartments.Add(apartment);
    }

    public IEnumerator<Apartment> GetEnumerator()
    {
        return apartments.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        Apartment a1 = new Apartment();
        a1.AddResident("Иван");
        a1.AddResident("Мария");

        Apartment a2 = new Apartment();
        a2.AddResident("Олег");

        House house = new House();
        house.AddApartment(a1);
        house.AddApartment(a2);

        foreach (Apartment apartment in house)
        {
            foreach (string resident in apartment)
            {
                Console.WriteLine(resident);
            }
            Console.WriteLine("---");
        }
    }
}

//Задание 3
//Создайте класс Гараж. Он должен содержать инфор
//мацию о машинах внутри гаража. Создайте класс Авто
//мобиль. Он должен содержать информацию об автомо
//биле. Реализуйте поддержку итератора для класса Гараж. 
//Протестируйте возможность использования foreach для 
//класса Гараж.

using System;

class Car
{
    public string Model { get; set; }

    public Car(string model)
    {
        Model = model;
    }

    public override string ToString()
    {
        return Model;
    }
}

class Garage : IEnumerable<Car>
{
    private List<Car> cars = new List<Car>();

    public void AddCar(Car car)
    {
        cars.Add(car);
    }

    public IEnumerator<Car> GetEnumerator()
    {
        return cars.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        Garage garage = new Garage();
        garage.AddCar(new Car("BMW"));
        garage.AddCar(new Car("Audi"));

        foreach (Car car in garage)
        {
            Console.WriteLine(car);
        }
    }
}

//Задание 1: 
//Создайте приложение для учёта сотрудников. Необходимо 
//хранить следующую информацию: 
// ФИО
// Должность 
// Заработная плата 
// Рабочий email  
//Для хранения данных сотрудников используйте класс List<T>. 
//Приложение должно предоставлять такую функциональность: 
// Добавление сотрудников 
// Удаление сотрудников 
// Изменение информации о сотрудниках 
// Поиск сотрудников по параметрам 
// Сортировка сотрудников по параметрам 

using System;

class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public decimal Salary { get; set; }
    public string Email { get; set; }

    public override string ToString()
    {
        return $"{FullName} | {Position} | {Salary} | {Email}";
    }
}

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>();

        employees.Add(new Employee
        {
            FullName = "Иванов И.И.",
            Position = "Менеджер",
            Salary = 50000,
            Email = "ivan@mail.com"
        });

        employees.Add(new Employee
        {
            FullName = "Петров П.П.",
            Position = "Инженер",
            Salary = 60000,
            Email = "petrov@mail.com"
        });

        employees.Sort((a, b) => a.Salary.CompareTo(b.Salary));

        foreach (Employee emp in employees)
        {
            Console.WriteLine(emp);
        }
    }
}

//Задание 2: 
//Создайте приложение для учёта книг. Необходимо хранить 
//следующую информацию: 
// Название книги 
// ФИО автора 
// Жанр книги 
// Год выпуска 
//Для хранения сотрудников используйте класс LinkedList<T>. 
//Приложение должно предоставлять такую функциональность: 
// Добавление книг 
// Удаление книг 
// Изменение информации о книгах 
// Поиск книг по параметрам 
// Вставка книги в начало списка 
// Вставка книги в конец списка 
// Вставка книги в определенную позицию 
// Удаление книги из начала списка 
// Удаление книги из конца списка 
// Удаление книги из определенной позиции 

using System;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    public override string ToString()
    {
        return $"{Title} | {Author} | {Genre} | {Year}";
    }
}

class Program
{
    static void Main()
    {
        LinkedList<Book> books = new LinkedList<Book>();

        books.AddLast(new Book
        {
            Title = "1984",
            Author = "Оруэлл",
            Genre = "Антиутопия",
            Year = 1949
        });

        books.AddFirst(new Book
        {
            Title = "Мастер и Маргарита",
            Author = "Булгаков",
            Genre = "Роман",
            Year = 1967
        });

        foreach (Book book in books)
        {
            Console.WriteLine(book);
        }
    }
}

//Задание 3: 
//Создайте приложение, эмулирующее очередь в поликлинику. 
//Пациенты приходят к врачу и попадают в очередь. Если в 
//очереди три пациента и приходит четвёртый, он попадает в конец 
//очереди. Врач принимает по одному пациенту за определенный 
//момент времени. 
//При разработке приложения используйте класс PriorityQueue.  

using System;

class Program
{
    static void Main()
    {
        PriorityQueue<string, int> queue = new PriorityQueue<string, int>();

        queue.Enqueue("Пациент 1", 1);
        queue.Enqueue("Пациент 2", 2);
        queue.Enqueue("Пациент 3", 3);
        queue.Enqueue("Пациент 4", 4);

        while (queue.Count > 0)
        {
            Console.WriteLine("Приём: " + queue.Dequeue());
        }
    }
}