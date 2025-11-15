using System;


namespace practice13
{
    //ex1
    class Employee
    {
        public string Name { get; set; }
        public string Post { get; set; }
        public int Salary { get; set; }
        public string Date { get; set; }

        public Employee(string name, string post, int salary, string date)
        {
            Name = name;
            Post = post;
            Salary = salary;
            Date = date;
        }
    }

    class Manager : Employee
    {
        public int TeamSize { get; set; }

        public Manager(string name, string post, int salary, string date, int teamSize)
            : base(name, post, salary, date)
        {
            TeamSize = teamSize;
        }

        public void Meeting() => Console.WriteLine("Проводится собрание");
    }

    class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }

        public Developer(string name, string post, int salary, string date, string language)
            : base(name, post, salary, date)
        {
            ProgrammingLanguage = language;
        }

        public void Coding() => Console.WriteLine("Пишется код");
    }

    sealed class Director : Employee
    {
        public string Department { get; set; }

        public Director(string name, string post, int salary, string date, string department)
            : base(name, post, salary, date)
        {
            Department = department;
        }

        public void ApproveBudget() => Console.WriteLine("Бюджет утверждается");
    }

    //ex2
    abstract class BankAccount
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string Owner { get; set; }

        protected BankAccount(string number, string owner, decimal balance = 0)
        {
            AccountNumber = number;
            Owner = owner;
            Balance = balance;
        }
    }

    class CheckingAccount : BankAccount
    {
        public decimal OverdraftLimit { get; set; }

        public CheckingAccount(string number, string owner, decimal balance, decimal overdraftLimit)
            : base(number, owner, balance)
        {
            OverdraftLimit = overdraftLimit;
        }
    }

    class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string number, string owner, decimal balance, decimal interestRate)
            : base(number, owner, balance)
        {
            InterestRate = interestRate;
        }
    }

    class CreditAccount : BankAccount
    {
        public decimal CreditLimit { get; set; }
        public string MaturityPeriod { get; set; }

        public CreditAccount(string number, string owner, decimal balance, decimal creditLimit, string period)
            : base(number, owner, balance)
        {
            CreditLimit = creditLimit;
            MaturityPeriod = period;
        }
    }

    //ex3
    class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Date { get; set; }
        public bool Availability { get; set; }

        public LibraryItem(string title, string author, string date, bool availability)
        {
            Title = title;
            Author = author;
            Date = date;
            Availability = availability;
        }
    }

    class Book : LibraryItem
    {
        public int Pages { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string author, string date, bool availability, int pages, string isbn)
            : base(title, author, date, availability)
        {
            Pages = pages;
            ISBN = isbn;
        }
    }

    class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Periodicity { get; set; }

        public Magazine(string title, string author, string date, bool availability, int issueNumber, string periodicity)
            : base(title, author, date, availability)
        {
            IssueNumber = issueNumber;
            Periodicity = periodicity;
        }
    }

    class DVD : LibraryItem
    {
        public string Length { get; set; }
        public double Rating { get; set; }

        public DVD(string title, string author, string date, bool availability, string length, double rating)
            : base(title, author, date, availability)
        {
            Length = length;
            Rating = rating;
        }
    }

    class AudioBook : LibraryItem
    {
        public string Length { get; set; }
        public string Narrator { get; set; }

        public AudioBook(string title, string author, string date, bool availability, string length, string narrator)
            : base(title, author, date, availability)
        {
            Length = length;
            Narrator = narrator;
        }
    }

    //ex4
    class Course
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }

        public Course(string title, string description, string author, double price)
        {
            Title = title;
            Description = description;
            Author = author;
            Price = price;
        }
    }

    class VideoCourse : Course
    {
        public int CountVideos { get; set; }
        public string Length { get; set; }

        public VideoCourse(string title, string description, string author, double price, int videos, string length)
            : base(title, description, author, price)
        {
            CountVideos = videos;
            Length = length;
        }
    }

    class TextCourse : Course
    {
        public int CountChapters { get; set; }
        public double GeneralText { get; set; }

        public TextCourse(string title, string description, string author, double price, int countChapters, double generalText)
            : base(title, description, author, price)
        {
            CountChapters = countChapters;
            GeneralText = generalText;
        }
    }

    class InteractiveCourse : Course
    {
        public int CountExercise { get; set; }
        public string CheckingSystem { get; set; }

        public InteractiveCourse(string title, string description, string author, double price, int countExercise, string checkingSystem)
            : base(title, description, author, price)
        {
            CountExercise = countExercise;
            CheckingSystem = checkingSystem;
        }
    }

    //ex5
    class Animal
    {
        public string Species { get; set; }
        protected int Age { get; set; }
        public string Habitat { get; set; }
        protected string Diet { get; set; }

        public Animal(string species, int age, string habitat, string diet)
        {
            Species = species;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }
    }

    class Mammal : Animal
    {
        public string FurType { get; set; }
        public int GestationPeriod { get; set; }

        public Mammal(string species, int age, string habitat, string diet, string furType, int gestation)
            : base(species, age, habitat, diet)
        {
            FurType = furType;
            GestationPeriod = gestation;
        }
    }

    class Bird : Animal
    {
        public double Wingspan { get; set; }
        public string NestingType { get; set; }

        public Bird(string species, int age, string habitat, string diet, double wingspan, string nesting)
            : base(species, age, habitat, diet)
        {
            Wingspan = wingspan;
            NestingType = nesting;
        }
    }

    class Reptile : Animal
    {
        public string SkinType { get; set; }
        public double EnvironmentTemperature { get; set; }

        public Reptile(string species, int age, string habitat, string diet, string skinType, double temp)
            : base(species, age, habitat, diet)
        {
            SkinType = skinType;
            EnvironmentTemperature = temp;
        }
    }

    sealed class Fish : Animal
    {
        public string ScaleType { get; set; }
        public int HabitatDepth { get; set; }

        public Fish(string species, int age, string habitat, string diet, string scaleType, int depth)
            : base(species, age, habitat, diet)
        {
            ScaleType = scaleType;
            HabitatDepth = depth;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //   Задание 1
            Console.WriteLine("================ Задание 1 ================");

            var manager = new Manager("Павел", "Менеджер", 100000, "15.11.2025", 52);
            var developer = new Developer("Богдан", "Разработчик", 0, "15.11.2025", "C#");
            var director = new Director("Павел", "Директор", 520000, "15.11.2025", "IT");

            Console.WriteLine($"Имя: {manager.Name}, должность: {manager.Post}, зарплата: {manager.Salary}, дата приёма: {manager.Date}, размер команды: {manager.TeamSize}");
            manager.Meeting();

            Console.WriteLine($"Имя: {developer.Name}, должность: {developer.Post}, зарплата: {developer.Salary}, дата приёма: {developer.Date}, язык программирования: {developer.ProgrammingLanguage}");
            developer.Coding();

            Console.WriteLine($"Имя: {director.Name}, должность: {director.Post}, зарплата: {director.Salary}, дата приёма: {director.Date}, отдел: {director.Department}");
            director.ApproveBudget();
            Console.WriteLine();

            //   Задание 2
            Console.WriteLine("================ Задание 2 ================");

            var checking = new CheckingAccount("1", "Павел", 69, 500);
            var savings = new SavingsAccount("2", "Богдан", 10000, 5.5m);
            var credit = new CreditAccount("3", "Алексей Михайлов", 0, 5000000, "30 дней");

            Console.WriteLine($"Текущий счёт: {checking.AccountNumber}, Владелец: {checking.Owner}, Баланс: {checking.Balance}, овердрафт: {checking.OverdraftLimit}");
            Console.WriteLine($"Сберегательный: {savings.AccountNumber}, Владелец: {savings.Owner}, Баланс: {savings.Balance}, ставка: {savings.InterestRate}%");
            Console.WriteLine($"Кредитный: {credit.AccountNumber}, Владелец: {credit.Owner}, Баланс: {credit.Balance}, лимит: {credit.CreditLimit}");
            Console.WriteLine();

            //   Задание 3
            Console.WriteLine("================ Задание 3 ================");

            var book = new Book("Книга цитат папича", "Каширский М.; Садыков Х.", "2024", true, 80, "978-5-00244-877-7");
            var magazine = new Magazine("Playbuy", "Хз", "2025", true, 12, "Ежемесячно");
            var dvd = new DVD("Интерстеллар", "К. Нолан", "2014", true, "2ч49м", 8.6);
            var audiobook = new AudioBook("Гарри Поттер", "Дж. Роулинг", "2002", true, "много", "Хз");

            Console.WriteLine($"Книга: {book.Title} ({book.Pages} стр., ISBN: {book.ISBN})");
            Console.WriteLine($"Журнал: {magazine.Title}, №{magazine.IssueNumber}, {magazine.Periodicity}");
            Console.WriteLine($"DVD: {dvd.Title}, длительность: {dvd.Length}, рейтинг: {dvd.Rating}");
            Console.WriteLine($"Аудиокнига: {audiobook.Title}, читает: {audiobook.Narrator}");
            Console.WriteLine();

            //   Задание 4
            Console.WriteLine("================ Задание 4 ================");

            var video = new VideoCourse("C# для начинающих", "Основы", "Максим Сергеевич", 0, 20, "30ч");
            var text = new TextCourse("Математика", "Теория", "Павел", 52000, 15, 500);
            var interactive = new InteractiveCourse("Dora 2", "Практика", "Богдан", 10, 30, "Вручную");

            Console.WriteLine($"Видеокурс: {video.Title}, автор: {video.Author}, видео: {video.CountVideos}, длительность: {video.Length}");
            Console.WriteLine($"Текстовый: {text.Title}, автор: {text.Author}, глав: {text.CountChapters}, объём: {text.GeneralText} стр");
            Console.WriteLine($"Интерактивный: {interactive.Title}, автор: {interactive.Author}, упражнений: {interactive.CountExercise}, проверка: {interactive.CheckingSystem}");
            Console.WriteLine();

            //   Задание 5
            Console.WriteLine("================ Задание 5 ================");

            var mammal = new Mammal("Лев", 5, "Саванна", "Мясо", "Короткий", 11);
            var bird = new Bird("Орёл", 3, "Горы", "Мелкие животные", 2.3, "Скальное");
            var reptile = new Reptile("Игуана", 2, "Тропики", "Растения", "Чешуйчатая", 28.5);
            var fish = new Fish("Клоун", 1, "Риф", "Планктон", "Мелкая", 15);

            Console.WriteLine($"Млекопитающее: {mammal.Species}, мех: {mammal.FurType}, беременность: {mammal.GestationPeriod} мес");
            Console.WriteLine($"Птица: {bird.Species}, размах: {bird.Wingspan} м, гнёзда: {bird.NestingType}");
            Console.WriteLine($"Рептилия: {reptile.Species}, кожа: {reptile.SkinType}, температура: {reptile.EnvironmentTemperature}°C");
            Console.WriteLine($"Рыба: {fish.Species}, чешуя: {fish.ScaleType}, глубина: {fish.HabitatDepth} м");


            Console.ReadLine();
        }
    }
}